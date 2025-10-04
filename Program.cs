// Decompiled with JetBrains decompiler
// Type: Program
// Assembly: QRCerts.Api, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 727CB6D4-E29D-47B1-9E4A-93BB4836AB5B
// Assembly location: C:\Users\allco\Downloads\QRCerts_full\src\QRCerts.Api\bin\Release\net8.0\publish\QRCerts.Api.dll

using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using QRCerts.Api.Services;
using System;
using System.Text;

#nullable enable
WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
string pathBase = builder.Configuration["PathBase"];
if (!string.IsNullOrWhiteSpace(pathBase))
  RoutingServiceCollectionExtensions.AddRouting(builder.Services, (Action<RouteOptions>) (o => o.AppendTrailingSlash = false));
MvcServiceCollectionExtensions.AddControllersWithViews(builder.Services);
EndpointMetadataApiExplorerServiceCollectionExtensions.AddEndpointsApiExplorer(builder.Services);
SwaggerGenServiceCollectionExtensions.AddSwaggerGen(builder.Services);
ServiceCollectionServiceExtensions.AddSingleton<IConfiguration>(builder.Services, (IConfiguration) builder.Configuration);
ServiceCollectionServiceExtensions.AddScoped<IAdminUserService, AdminUserService>(builder.Services);
ServiceCollectionServiceExtensions.AddScoped<IAlumnosService, AlumnosService>(builder.Services);
ServiceCollectionServiceExtensions.AddScoped<ICertificadosService, CertificadosService>(builder.Services);
ServiceCollectionServiceExtensions.AddScoped<ICursosService, CursosService>(builder.Services);
ServiceCollectionServiceExtensions.AddScoped<IEmisionService, EmisionService>(builder.Services);
ServiceCollectionServiceExtensions.AddScoped<ILayoutService, LayoutService>(builder.Services);
ServiceCollectionServiceExtensions.AddScoped<IOtecService, OtecService>(builder.Services);
ServiceCollectionServiceExtensions.AddScoped<IOtecUserService, OtecUserService>(builder.Services);
ServiceCollectionServiceExtensions.AddScoped<IPdfService, PdfService>(builder.Services);
ServiceCollectionServiceExtensions.AddScoped<IQrService, QrService>(builder.Services);
ServiceCollectionServiceExtensions.AddScoped<IVerifyService, VerifyService>(builder.Services);
ServiceCollectionServiceExtensions.AddScoped<IRegistroAlumnosService, RegistroAlumnosService>(builder.Services);
CorsServiceCollectionExtensions.AddCors(builder.Services, (Action<CorsOptions>) (options => options.AddPolicy("default", (Action<CorsPolicyBuilder>) (policy => policy.WithOrigins("http://localhost:3000", "http://localhost:3001", "https://localhost:3000", "https://localhost:3001").AllowAnyHeader().AllowAnyMethod().AllowCredentials()))));
IConfigurationSection jwtSettings = builder.Configuration.GetSection("Jwt");
string secretKey = jwtSettings["Key"] ?? "DefaultSecretKeyForDevelopment123456789";
JwtBearerExtensions.AddJwtBearer(AuthenticationServiceCollectionExtensions.AddAuthentication(builder.Services, (Action<AuthenticationOptions>) (options =>
{
  options.DefaultAuthenticateScheme = "Bearer";
  options.DefaultChallengeScheme = "Bearer";
})), (Action<JwtBearerOptions>) (options => options.TokenValidationParameters = new TokenValidationParameters()
{
  ValidateIssuer = true,
  ValidateAudience = true,
  ValidateLifetime = true,
  ValidateIssuerSigningKey = true,
  ValidIssuer = jwtSettings["Issuer"] ?? "QRCerts",
  ValidAudience = jwtSettings["Audience"] ?? "QRCerts",
  IssuerSigningKey = (SecurityKey) new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey))
}));
PolicyServiceCollectionExtensions.AddAuthorization(builder.Services);
ServiceCollectionServiceExtensions.AddScoped<QrService>(builder.Services);
ServiceCollectionServiceExtensions.AddScoped<PdfService>(builder.Services);
ServiceCollectionServiceExtensions.AddScoped<CertificadosService>(builder.Services);
WebApplication webApplication = builder.Build();
if (!string.IsNullOrWhiteSpace(pathBase))
  UsePathBaseExtensions.UsePathBase(webApplication, (PathString) pathBase);
if (HostEnvironmentEnvExtensions.IsDevelopment(webApplication.Environment))
{
  SwaggerBuilderExtensions.UseSwagger(webApplication);
  SwaggerUIBuilderExtensions.UseSwaggerUI(webApplication);
}
StaticFileExtensions.UseStaticFiles(webApplication);
EndpointRoutingApplicationBuilderExtensions.UseRouting(webApplication);
CorsMiddlewareExtensions.UseCors(webApplication, "default");
AuthAppBuilderExtensions.UseAuthentication(webApplication);
AuthorizationAppBuilderExtensions.UseAuthorization(webApplication);
ControllerEndpointRouteBuilderExtensions.MapControllers(webApplication);
ControllerEndpointRouteBuilderExtensions.MapControllerRoute(webApplication, "verify", "v/{code}", (object) new
{
  controller = "Verify",
  action = "Index"
});
EndpointRouteBuilderExtensions.MapFallback(webApplication, (Delegate) (() => Results.NotFound<string>("Ruta no encontrada")));
webApplication.Run();
