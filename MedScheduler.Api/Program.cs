using FluentValidation;
using FluentValidation.AspNetCore;
using MedScheduler.Api.Endpoints;
using MedScheduler.Api.Exceptions;
using MedScheduler.Api.Ioc;
using MedScheduler.Application.Validators;
using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder();

builder.Configuration
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: false, reloadOnChange: true)
    .AddEnvironmentVariables();

builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();
builder.Logging.AddEventSourceLogger();

if (builder.Environment.IsDevelopment())
{
    builder.Logging.AddConsole();
}
else
{
    builder.Logging.AddConsole();
}

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddCors(options =>
{
    options.AddPolicy("MedSchedulerPolicy",
        policy =>
        {
            if (builder.Environment.IsDevelopment())
            {
                policy.AllowAnyOrigin()
                      .AllowAnyHeader()
                      .AllowAnyMethod();
            }
            else
            {
                policy.WithOrigins(
                        "http://localhost",
                        "https://localhost",
                        "http://localhost:80",
                        "https://localhost:80",
                        "http://localhost:3000",
                        "https://localhost:3000",
                        "http://localhost:3001",
                        "https://localhost:3001",
                        "http://localhost:8080",
                        "https://localhost:8080",
                        "http://localhost:5173",
                        "https://localhost:5173",
                        "http://localhost:4200",
                        "https://localhost:4200"
                    )
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowCredentials();
            }
        });
});

builder.Services.AddApiVersioning(opt =>
    {
        opt.ReportApiVersions = true;
        opt.AssumeDefaultVersionWhenUnspecified = true;
        opt.DefaultApiVersion = new Asp.Versioning.ApiVersion(1, 0);
    })
    .AddApiExplorer(opt =>
    {
        opt.GroupNameFormat = "'v'VVV";
        opt.SubstituteApiVersionInUrl = true;
    })
    .EnableApiVersionBinding();

builder.Services.ConfigureAppDependencies(builder.Configuration);
builder.Services.AddAntiforgery();

builder.Services.AddValidatorsFromAssemblyContaining<UserCreateRequestValidator>();
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddFluentValidationClientsideAdapters();

var app = builder.Build();

app.UseMiddleware<ExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("MedSchedulerPolicy");
app.UseAuthentication();
app.UseAuthorization();

app.UseAntiforgery();
app.MapEndpoints();
app.Run();