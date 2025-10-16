using System.Text;
using MedScheduler.Application.Contracts;
using MedScheduler.Application.Services;
using MedScheduler.Infra.Data;
using MedScheduler.Infra.Repositories;
using MedScheduler.Shareable.Contracts;
using MedScheduler.Shareable.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

namespace MedScheduler.Api.Ioc;

public static class AppServiceCollectionExtensions
{
    public static void ConfigureAppDependencies(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddAuthService(configuration);
        services.ConfigureMedScheduleContext(configuration);
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IPasswordManager, PasswordManagerService>();
        services.AddScoped<IUserInfo, UserInfo>();
        services.AddScoped<IDoctorService, DoctorService>();
        services.AddScoped<IPatientScheduleService, PatientScheduleService>();
    }

    private static void ConfigureMedScheduleContext(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHttpContextAccessor();
        services.AddDbContext<MedSchedulerContext>(options =>
            options.UseNpgsql(configuration["ConnectionStrings:MedSchedulerContext"]));
        services.AddScoped<UserRepository>();
        services.AddScoped<DoctorRepository>();
        services.AddScoped<PatientScheduleRepository>();
    }

    private static void AddAuthService(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddControllers(options => { options.Filters.Add(new IgnoreAntiforgeryTokenAttribute()); });
        services.AddServiceAuthenticator(configuration);
        services.AddServiceAuthorization();
        services.AddServiceSwagger();
    }

    private static void AddServiceAuthenticator(this IServiceCollection services, IConfiguration configuration)
    {
        var key = Encoding.ASCII.GetBytes(configuration["Auth:Key"]!);
        var issuer = configuration["Auth:Issuer"] ?? "MedScheduler";
        var audience = configuration["Auth:Audience"] ?? "MedScheduler-Users";
        
        services.AddAuthentication(x =>
        {
            x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        }).AddJwtBearer(x =>
        {
            x.RequireHttpsMetadata = false; // Allow HTTP in development
            x.SaveToken = true;
            x.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = true,
                ValidIssuer = issuer,
                ValidateAudience = true,
                ValidAudience = audience,
                ValidateLifetime = true,
                ClockSkew = TimeSpan.FromMinutes(5),
                RequireExpirationTime = true
            };
        });
    }

    private static void AddServiceAuthorization(this IServiceCollection services)
    {
        services.AddAuthorizationBuilder()
            .AddPolicy("Doctor", policy => policy.RequireRole("Doctor"))
            .AddPolicy("Patient", policy => policy.RequireRole("Patient"));
    }

    private static void AddServiceSwagger(this IServiceCollection services)
    {
        services.AddSwaggerGen(c =>
        {
            c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Name = "Authorization",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.ApiKey,
                Scheme = "Bearer"
            });
            c.AddSecurityRequirement(new OpenApiSecurityRequirement()
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        },
                        Scheme = "oauth2",
                        Name = "Bearer",
                        In = ParameterLocation.Header,
                    },
                    new List<string>()
                }
            });
        });
    }
}