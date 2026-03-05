
using System.Text;
using Ecom.Application.Common.Interfaces.Persistence;
using Ecom.Application.Common.Interfaces.Services;
using Ecom.Application.Features.Authentication.Common.Interfaces;
using Ecom.Domain.Entities;
using Ecom.Infrastructure.Identity.Services;
using Ecom.Infrastructure.Identity.Options;
using Ecom.Infrastructure.Email.Services;
using Ecom.Infrastructure.Email.Options;
using Ecom.Infrastructure.Persistence;
using Ecom.Infrastructure.Persistence.Seeder;
using Ecom.Infrastructure.Persistence.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Ecom.Infrastructure.RedisCache.Options;
using Ecom.Infrastructure.RedisCache.Services;
using StackExchange.Redis;
using Ecom.Infrastructure.Services;
using Ecom.Infrastructure.Cronjob;
using Quartz;

namespace Ecom.Infrastructure
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, ConfigurationManager configuration)
        {
            // Đăng ký các module con
            services.AddPersistence(configuration);
            services.AddAuth(configuration);
            services.AddRedisCache(configuration);
            services.AddQuartzConfig();

            // Cấu hình options
            services.Configure<JwtSettings>(configuration.GetSection(JwtSettings.SectionName));
            services.Configure<EmailSettings>(configuration.GetSection(EmailSettings.SectionName));
            services.Configure<OtpSettings>(configuration.GetSection(OtpSettings.SectionName));
            services.Configure<LockoutSettings>(configuration.GetSection(LockoutSettings.SectionName));
            services.Configure<RefreshTokenSettings>(configuration.GetSection(RefreshTokenSettings.SectionName));
            services.Configure<MfaSettings>(configuration.GetSection(MfaSettings.SectionName));
            services.Configure<RedisOptions>(configuration.GetSection(RedisOptions.SectionName));
            services.Configure<GoogleAuthSettings>(configuration.GetSection(GoogleAuthSettings.SectionName));


            services.AddSingleton<IDelayProvider, DelayProvider>();
            // Đăng ký services
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<ITokenService, TokenService>();
            services.AddScoped<IMfaService, MfaService>();
            services.AddScoped<IEmailService, EmailService>();
            services.AddScoped<IEmailTemplateService, EmailTemplateService>();
            services.AddScoped<IUserManagementService, UserManagerService>();
            services.AddScoped<IGoogleOAuthService, GoogleOAuthService>();
            services.AddScoped<IIdentityService, IdentityService>();
            services.AddScoped<IUserTokenService, UserTokenService>();
            services.AddScoped<ICookieService, CookieService>();
            services.AddScoped<ICurrentUserService, CurrentUserService>();
            services.AddScoped<ICacheService, RedisCacheService>();
            services.AddScoped<IApplicationDbContextSeeder, ApplicationDbContextSeeder>();

            // Đăng ký HttpContextAccessor để sử dụng trong CookieService
            services.AddHttpContextAccessor();

            //Đăng ký để sử dụng HttpClient cho GoogleOAuthService
            services.AddHttpClient<IGoogleOAuthService, GoogleOAuthService>();

            return services;
        }


        public static IServiceCollection AddQuartzConfig(this IServiceCollection services)
        {
            services.AddQuartz(q =>
            {
                // ===== Job 1: Remove Expired Tokens =====
                var removeExpiredTokensJobKey = new JobKey(nameof(ExpiredTokenCleanupJob));

                q.AddJob<ExpiredTokenCleanupJob>(opts =>
                    opts.WithIdentity(removeExpiredTokensJobKey));

                q.AddTrigger(opts => opts
                    .ForJob(removeExpiredTokensJobKey)
                    .WithIdentity($"{nameof(ExpiredTokenCleanupJob)}-trigger")
                    .WithCronSchedule("0 */2 * * * ?")); // Every 2 minutes

                // ===== Job 2: ?? =====

            });

            services.AddQuartzHostedService(options =>
            {
                options.WaitForJobsToComplete = true;
            });
            return services;
        }

        public static IServiceCollection AddRedisCache(this IServiceCollection services, ConfigurationManager configuration)
        {
            services.AddSingleton<IConnectionMultiplexer>(sp =>
            {
                var configurationRedis = configuration.GetValue<string>("RedisOptions:ConnectionString");
                return ConnectionMultiplexer.Connect(configurationRedis!);
            });
            return services;
        }

        public static IServiceCollection AddPersistence(this IServiceCollection services, ConfigurationManager configuration)
        {
            services.AddDbContext<ApplicationDbContext>(option =>
            {
                option.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
            });
            return services;
        }

        public static IServiceCollection AddAuth(this IServiceCollection services, ConfigurationManager configuration)
        {
            services.AddDataProtection();
            services.AddIdentityCore<AppUser>(options =>
            {
                // Cho phép tất cả ký tự

                options.Password.RequireDigit = false;
                options.Password.RequireLowercase = false;
                options.Password.RequireUppercase = false;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequiredLength = 8;

                // User settings
                options.User.RequireUniqueEmail = true;
                options.User.AllowedUserNameCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+ àáảãạăắặẳẵâấầẩẫậèéẻẽẹêếềểễệ..."; // Cho phép tất cả ký tự, bao gồm cả tiếng Việt có dấu

                // SignIn settings
                options.SignIn.RequireConfirmedEmail = true;
                options.SignIn.RequireConfirmedAccount = true;

                // Lockout settings
                options.Lockout.AllowedForNewUsers = false;
                options.Lockout.MaxFailedAccessAttempts = configuration.GetValue<int>("LockoutSettings:MaxFailedAccessAttempts"); // Lockout after 5 failed attempts
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromDays(configuration.GetValue<int>("LockoutSettings:LockoutDurationInDays")); // Lockout duration of 5 days
            })
            .AddUserManager<UserManager<AppUser>>()
            .AddRoles<AppRole>()
            .AddRoleManager<RoleManager<AppRole>>()
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();


            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["JwtSettings:Secret"] ?? "")),
                    ValidateIssuer = true,
                    ValidIssuer = configuration["JwtSettings:Issuer"],
                    ValidateAudience = false,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero
                };
            });
            return services;
        }
    }
}