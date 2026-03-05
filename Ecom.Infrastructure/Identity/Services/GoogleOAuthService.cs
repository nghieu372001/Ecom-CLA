

using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Ecom.Application.Common.Interfaces.Persistence;
using Ecom.Application.Common.Interfaces.Services;
using Ecom.Application.Common.Results;
using Ecom.Application.Features.Authentication.Common.Interfaces;
using Ecom.Application.Features.Authentication.Models;
using Ecom.Domain.Entities;
using Ecom.Domain.Enums;
using Ecom.Domain.Errors;
using Ecom.Infrastructure.Identity.Options;
using ErrorOr;
using Google.Apis.Auth;
using Microsoft.Extensions.Options;

namespace Ecom.Infrastructure.Identity.Services;

public class GoogleOAuthService : IGoogleOAuthService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IUserManagementService _userManagerService;
    private readonly IIdentityService _identityService;
    private readonly GoogleAuthSettings _googleOAuthSettings;
    private readonly ITokenService _tokenService;
    private readonly IDeviceService _deviceService;
    private readonly HttpClient _httpClient;

    public GoogleOAuthService(IOptions<GoogleAuthSettings> googleOAuthSettings, HttpClient httpClient, IUnitOfWork unitOfWork, IUserManagementService userManagerService, IIdentityService identityService, ITokenService tokenService, IDeviceService deviceService)
    {
        _unitOfWork = unitOfWork;
        _userManagerService = userManagerService;
        _identityService = identityService;
        _googleOAuthSettings = googleOAuthSettings.Value;
        _tokenService = tokenService;
        _deviceService = deviceService;
        _httpClient = httpClient;
    }
    public string GetAuthorizationUrl(string userAgent, string ip, CancellationToken cancellationToken)
    {
        var clientId = _googleOAuthSettings.ClientId;
        var redirectUri = _googleOAuthSettings.RedirectUri;
        string[] scopes =
        [
            "https://www.googleapis.com/auth/userinfo.profile",
            "https://www.googleapis.com/auth/userinfo.email"
        ];

        // Tạo state base64
        var stateObj = new { UserAgent = userAgent, Ip = ip };
        var stateJson = JsonSerializer.Serialize(stateObj);
        var stateBase64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(stateJson));

        var queryParams = new Dictionary<string, string>
        {
            ["client_id"] = clientId, //ID của ứng dụng bạn đã đăng ký trên Google Cloud Console
            ["redirect_uri"] = redirectUri, //khi user đăng nhập xong, Google sẽ redirect về URL này
            ["response_type"] = "code", //Google sẽ trả về một code tạm thời → sau đó backend dùng code này để đổi lấy access_token
            ["scope"] = string.Join(" ", scopes), //Danh sách quyền mà app xin phép truy cập
            ["access_type"] = "offline", //Yêu cầu Google cấp thêm refresh_token (bên cạnh access_token)
            ["include_granted_scopes"] = "true", //Nếu user đã từng cấp quyền cho app rồi thì lần sau sẽ không hiện prompt nữa
            ["state"] = stateBase64 //Giá trị ngẫu nhiên (encode Base64) do bạn tự tạo, gửi đi rồi Google sẽ trả lại y nguyên khi redirect về
        };

        var queryString = string.Join("&", queryParams.Select(kvp => $"{kvp.Key}={Uri.EscapeDataString(kvp.Value)}"));

        return $"https://accounts.google.com/o/oauth2/v2/auth?{queryString}";
    }

    public async Task<ErrorOr<GoogleOAuthResult>> GoogleCallback(string code, string state, CancellationToken cancellationToken)
    {
        // 1. Parse và validate state
        var clientInfo = ExtractClientInfoFromState(state);

        // 2. Exchange code for tokens
        var tokenResult = await ExchangeCodeForTokenAsync(code, cancellationToken);
        if (tokenResult.IsError)
            return tokenResult.Errors;

        // 3. Validate Google ID token
        var payloadResult = await ValidateGoogleTokenAsync(tokenResult.Value);
        if (payloadResult.IsError)
            return payloadResult.Errors;

        var payload = payloadResult.Value;

        // 4. Get or create user
        var userResult = await GetOrCreateUserAsync(payload, cancellationToken);
        if (userResult.IsError)
            return userResult.Errors;

        var user = userResult.Value;

        // 5. Generate authentication tokens (parallel tasks)
        var device = await _deviceService.ResolveAndPersistDeviceAsync(user.Id, clientInfo.UserAgent, clientInfo.Ip, cancellationToken);
        var accessToken = await _tokenService.GenerateAccessTokenAsync(user);

        // 6. Create and persist refresh token
        var refreshToken = _tokenService.GenerateRefreshToken(user);
        refreshToken.DeviceId = device.Id;

        _unitOfWork.RefreshTokens.Add(refreshToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new GoogleOAuthResult(user.Email!, new AuthenticatedResult(accessToken, refreshToken.Token));
    }


    #region private methods
    private ClientInfo ExtractClientInfoFromState(string state)
    {
        if (string.IsNullOrEmpty(state)) return new ClientInfo(string.Empty, string.Empty);

        try
        {
            var json = Encoding.UTF8.GetString(Convert.FromBase64String(state));
            var stateData = JsonSerializer.Deserialize<ClientInfo>(json);
            return new ClientInfo(
                stateData?.UserAgent ?? string.Empty,
                stateData?.Ip ?? string.Empty
            );
        }
        catch
        {
            return new ClientInfo(string.Empty, string.Empty);
        }
    }

    private async Task<ErrorOr<string>> ExchangeCodeForTokenAsync(string code, CancellationToken cancellationToken)
    {
        try
        {
            var requestData = new Dictionary<string, string>
            {
                ["code"] = code,
                ["client_id"] = _googleOAuthSettings.ClientId,
                ["client_secret"] = _googleOAuthSettings.ClientSecret,
                ["redirect_uri"] = _googleOAuthSettings.RedirectUri,
                ["grant_type"] = "authorization_code"
            };

            var response = await _httpClient.PostAsync("https://oauth2.googleapis.com/token", new FormUrlEncodedContent(requestData), cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
                return Error.Failure(
                    "GoogleOAuth.TokenExchangeFailed",
                    $"Failed to exchange code for token. Status: {response.StatusCode}. Message: {errorContent}");
            }

            var jsonResponse = await response.Content.ReadAsStringAsync(cancellationToken);
            using var doc = JsonDocument.Parse(jsonResponse);
            var idToken = doc.RootElement.GetProperty("id_token").GetString();
            if (string.IsNullOrEmpty(idToken))
            {
                return Error.Failure("GoogleOAuth.InvalidToken", "id_token is missing or empty in Google response.");
            }

            return idToken;
        }
        catch (HttpRequestException ex)
        {
            return Error.Failure(
                "GoogleOAuth.NetworkError",
                $"Network error while communicating with Google: {ex.Message}");
        }
        catch (JsonException ex)
        {
            return Error.Failure(
                "GoogleOAuth.InvalidResponse",
                $"Invalid JSON response from Google: {ex.Message}");
        }
    }

    private async Task<ErrorOr<GoogleJsonWebSignature.Payload>> ValidateGoogleTokenAsync(string idToken)
    {
        try
        {
            var payload = await GoogleJsonWebSignature.ValidateAsync(idToken);

            if (string.IsNullOrEmpty(payload.Email))
            {
                return Error.Failure("GoogleOAuth.InvalidPayload", "Email is missing in Google token payload.");
            }

            return payload;
        }
        catch (InvalidJwtException ex)
        {
            return Error.Failure("GoogleOAuth.InvalidToken", $"Invalid Google ID token: {ex.Message}");
        }
    }
    private async Task<ErrorOr<AppUser>> GetOrCreateUserAsync(GoogleJsonWebSignature.Payload payload, CancellationToken cancellationToken)
    {
        var user = await _unitOfWork.Users.FindByEmailAsync(payload.Email);

        if (user is not null)
            return user;

        // User doesn't exist, create new one
        return await CreateUserFromGoogleAsync(payload, cancellationToken);
    }
    private async Task<ErrorOr<AppUser>> CreateUserFromGoogleAsync(GoogleJsonWebSignature.Payload payload, CancellationToken cancellationToken)
    {
        var role = await _unitOfWork.Roles.GetRole(RoleName.Client.ToString());
        if (role is null)
        {
            return DomainErrors.Role.NotFound;
        }

        var newUser = new AppUser
        {
            Email = payload.Email,
            UserName = payload.Name ?? payload.Email.Split('@')[0],
            PhoneNumber = string.Empty,
            AvatarUrl = payload.Picture ?? string.Empty,
        };

        // Random password for Google OAuth users
        var randomPassword = GenerateSecureRandomPassword();

        var createResult = await _identityService.CreateUserAsync(newUser, randomPassword, cancellationToken);
        if (createResult.IsError)
        {
            return Error.Failure(
                "GoogleOAuth.UserCreationFailed",
                string.Join("; ", createResult.Errors.Select(e => e.Description)));
        }

        var roleResult = await _userManagerService.AddToRoleAsync(
            newUser,
            RoleName.Client.ToString(),
            cancellationToken);

        if (roleResult.IsError)
        {
            return Error.Failure(
                "GoogleOAuth.RoleAssignmentFailed",
                "User created but failed to assign role.");
        }

        return newUser;
    }
    private static string GenerateSecureRandomPassword()
    {
        // More secure than Guid
        return Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
    }
    #endregion
}

