using Microsoft.AspNetCore.Diagnostics;
using UserManagementAPI.Middleware;
using Microsoft.Extensions.Hosting;
using Microsoft.AspNetCore.Authentication.JwtBearer;

public partial class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddOpenApi();
        builder.Services.AddControllers();

        // JWT
        builder.Services.AddSingleton<UserManagementAPI.Services.JwtTokenService>();
        object value = builder.Services.AddAuthentication("Bearer")
            .AddJwtBearer("Bearer", options =>
            {
                options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = builder.Configuration["Jwt:Issuer"] ?? "UserManagementAPI",
                    ValidAudience = builder.Configuration["Jwt:Audience"] ?? "UserManagementAPIClient",
                    IssuerSigningKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(
                        builder.Configuration["Jwt:Key"] ?? "supersecretkey1234567890"))
                };
            });

        builder.Services.AddAuthorization();

        builder.Services.AddSingleton<UserManagementAPI.Repositories.IUserRepository, UserManagementAPI.Repositories.InMemoryUserRepository>();

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
        }

        // Global exception handling middleware (consistent JSON error responses & logging)
        app.UseExceptionHandlingMiddleware();

        // Request/Response logging middleware (auditing)
        app.UseRequestResponseLogging();

        // Authentication & Authorization
        app.UseAuthentication();
        app.UseAuthorization();

        app.UseHttpsRedirection();

        // Redirect root to users endpoint
        app.MapGet("/", () => Results.Redirect("/api/users"));

        app.MapControllers();

        app.Run();
    }
}