using System.Text;
using GameApi.Controllers;
using GameApi.Data;
using GameApi.DTOs;
using GameApi.Models;
using GameApi.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using MySqlConnector;

var migrate = args.Contains("--migrate", StringComparer.Ordinal);
var builder = WebApplication.CreateBuilder(args.Where(arg => arg != "--migrate").ToArray());
var config = builder.Configuration;
var jwtSecret = config["Jwt:Key"];
if (jwtSecret is null || Encoding.UTF8.GetByteCount(jwtSecret) < 32)
    throw new InvalidOperationException("Set Jwt:Key to a secret of at least 32 UTF-8 bytes.");

var jwt = new JwtSettings("GameApi", "GameApi", new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret)));
var connectionString = config.GetConnectionString("GameDb");
if (string.IsNullOrWhiteSpace(connectionString))
    throw new InvalidOperationException("Set ConnectionStrings:GameDb.");

var connection = new MySqlConnectionStringBuilder(connectionString)
{
    DateTimeKind = MySqlDateTimeKind.Utc,
    Password = config["MySql:Password"]
        ?? throw new InvalidOperationException("Set MySql:Password.")
};
var serverVersion = ServerVersion.Parse(config["MySql:ServerVersion"] ?? "26.10.0-mysql");

builder.Services.AddControllers();
builder.Services.AddCors(options => options.AddDefaultPolicy(policy =>
    policy.WithOrigins("http://localhost:3000").AllowAnyHeader().AllowAnyMethod()));
builder.Services.AddDbContext<GameDbContext>(options =>
    options.UseMySql(connection.ConnectionString, serverVersion));
builder.Services.AddSingleton(jwt);
builder.Services.AddScoped<IPasswordHasher<Account>, PasswordHasher<Account>>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<CharacterService>();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        options.Events = new JwtBearerEvents
        {
            OnChallenge = context =>
            {
                context.HandleResponse();
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                context.Response.Headers.WWWAuthenticate = JwtBearerDefaults.AuthenticationScheme;
                var message = context.AuthenticateFailure is null
                    ? "Bạn cần đăng nhập để thực hiện yêu cầu này"
                    : "Token không hợp lệ hoặc đã hết hạn";
                return context.Response.WriteAsJsonAsync(new ApiErrorDto(message), context.HttpContext.RequestAborted);
            }
        };
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt.Issuer,
            ValidateAudience = true,
            ValidAudience = jwt.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = jwt.Key,
            ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };
    });
builder.Services.AddAuthorization();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "GAM106 Lab 5 Game API", Version = "v1" });
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    });
    options.OperationFilter<AuthorizeOperationFilter>();
});

await using var app = builder.Build();
if (migrate)
{
    await using var scope = app.Services.CreateAsyncScope();
    var db = scope.ServiceProvider.GetRequiredService<GameDbContext>();
    await db.Database.MigrateAsync();
    return;
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseStatusCodePages(async context =>
{
    var response = context.HttpContext.Response;
    if (response.StatusCode == StatusCodes.Status404NotFound)
        await response.WriteAsJsonAsync(new ApiErrorDto("Không tìm thấy tài nguyên"),
            context.HttpContext.RequestAborted);
});
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
