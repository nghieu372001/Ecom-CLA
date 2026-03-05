using Ecom.Api;
using Ecom.Infrastructure;
using Ecom.Application;
using Ecom.Infrastructure.Persistence.Seeder;
using Ecom.Api.Middlewares;
var builder = WebApplication.CreateBuilder(args);


builder.Services.AddPresentation();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

app.UseRequestLocalization(); // Middleware xử lý localization(i18n)
app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseMiddleware<AccessTokenBlacklistMiddleware>(); // Middleware kiểm tra blacklist token trước khi vào Controller
app.UseAuthorization();
app.MapControllers();

//Seeder
using (var scope = app.Services.CreateScope())
{
  var seeder = scope.ServiceProvider.GetRequiredService<IApplicationDbContextSeeder>();
  await seeder.SeedAsync();
}

app.Run();
