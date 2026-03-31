
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using ISeaAPI;
using ISeaAPI.Providers;
using ISeaAPI.Security;
using NLog;
using System.IdentityModel.Tokens.Jwt;
using System.Text;

var logger = LogManager.Setup()
    .LoadConfigurationFromFile("nlog.config")
    .GetCurrentClassLogger();

try
{
    logger.Info("START APPS...");

    var builder = WebApplication.CreateBuilder(args);

    builder.Services.Configure<IISServerOptions>(options =>
    {
        options.MaxRequestBodySize = 104857600; // 100 MB
    });

    builder.Services.Configure<KestrelServerOptions>(options =>
    {
        options.Limits.MaxRequestBodySize = 104857600; // 100 MB
    });

    // Add services to the container.

    builder.Services.AddControllers();
    builder.Services.AddSignalR();
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSingleton<JWTManager>();
    builder.Services.AddHttpClient();
    // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen();

    // 🔐 Add JWT Authentication
    builder.Services.AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.RequireHttpsMetadata = false;
        options.SaveToken = true;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = false,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("856FECBA3B06519C8EEEBC80BB080553856FECBA3B06519C8EEEBC80BB080553"))
        };

        // ✅ Custom response saat token salah / tidak dikirim
        options.Events = new JwtBearerEvents
        {
            OnChallenge = context =>
            {
                if (!context.Handled)
                {
                    context.HandleResponse();
                    context.Response.StatusCode = 999;
                    context.Response.ContentType = "application/json";
                    var result = System.Text.Json.JsonSerializer.Serialize(new { error = "Token tidak valid atau kadaluarsa" });
                    return context.Response.WriteAsync(result);
                }

                return Task.CompletedTask;
            }
        };
    });

    var app = builder.Build();
    SysConfig.Configuration = app.Configuration;
    // Configure the HTTP request pipeline.
    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }
    app.UseMiddleware<JwtMiddleware>();
    app.UseHttpsRedirection();
    app.UseStaticFiles();
    //app.MapHub<NotificationHub>("/NotificationHub");
    app.UseRouting();

    app.UseAuthentication(); // 🔐 JWT Auth Middleware
    app.UseAuthorization();

    // ROOT PAGE → penanda API running
    app.MapGet("/", () =>
    {
        return Results.Content(
            "<h2>✅ API is Running</h2><p>Service is up and running.</p>",
            "text/html"
        );
    });

    // HEALTH CHECK (optional tapi recommended)
    app.MapGet("/health", () => Results.Ok(new
    {
        status = "UP",
        time = DateTime.Now
    }));
    app.MapControllers(); // Wajib untuk [ApiController]

    app.Run();
}
catch (Exception ex)
{
    logger.Fatal(ex, "FAILURE APPS");
    throw;
}
finally
{
    LogManager.Shutdown(); // Menjamin semua log tersimpan
}