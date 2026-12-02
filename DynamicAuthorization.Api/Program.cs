using DynamicAuthorization.Api.Authorization;
using DynamicAuthorization.Application.Abstractions;
using DynamicAuthorization.Infrastructure.Persistence.Seed;
using DynamicAuthorization.Infrastructure.Presistence;
using DynamicAuthorization.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(@"Data Source=Data/app.db"));
builder.Services.AddScoped<IPermissionService, PermissionService>();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddAuthorization();
builder.Services.AddScoped<IAuthorizationHandler,PermissionAuthorizationHandler>();
builder.Services.AddSingleton<IAuthorizationPolicyProvider, PermissionAuthorizationPolicyProvider>();

var jwtIssuer = builder.Configuration["jwt:issuer"] ?? throw new InvalidOperationException("JWT issuer is not configured");
var jwtAudience = builder.Configuration["jwt:audience"] ?? throw new InvalidOperationException("JWT audience is not configured");
var jwtKey = builder.Configuration["jwt:key"] ?? throw new InvalidOperationException("JWT key is not configured");
var jwtExpiry = builder.Configuration.GetValue<int>("Jwt:ExpiryMinutes", 60);
if (jwtKey.Length < 32)
    {
    throw new InvalidOperationException("JWT key must be at least 32 characters long");
    }

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
            {
            ValidateIssuer = true,
            ValidIssuer = jwtIssuer,

            ValidateAudience = true,
            ValidAudience = jwtAudience,

            ValidateLifetime = true,

            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtKey)),

            ClockSkew = TimeSpan.Zero
            };
    });
builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();
builder.Services.AddAuthorization();

var app = builder.Build();
using (var scope = app.Services.CreateScope())
    {
    var context = scope.ServiceProvider
        .GetRequiredService<ApplicationDbContext>();

    await context.Database.MigrateAsync();

    await DatabaseSeeder.SeedAsync(context);
    }


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
    {
    app.MapOpenApi();
    }

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
