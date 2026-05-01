using catalog_api.Domain.Services;
using catalog_api.Infra.Mongo;
using catalog_api.Interface.Configuration;
using catalog_api.Messaging;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// =======================
// Controllers
// =======================
builder.Services.AddControllers();

// =======================
// MongoDB Settings (obrigatório agora)
// =======================
string? mongoConn =
    builder.Configuration["MongoSettings:ConnectionString"] ??
    builder.Configuration["MongoSettings__ConnectionString"];

string? mongoDb =
    builder.Configuration["MongoSettings:Database"] ??
    builder.Configuration["MongoSettings__Database"];

if (string.IsNullOrWhiteSpace(mongoConn))
    throw new InvalidOperationException(
        "MongoSettings:ConnectionString não configurada para Catalog API.");

if (string.IsNullOrWhiteSpace(mongoDb))
    throw new InvalidOperationException(
        "MongoSettings:Database não configurado para Catalog API.");

// =======================
// DI – Mongo
// =======================
builder.Services.AddSingleton<CatalogMongoContext>();
builder.Services.AddScoped<CatalogService>();

// =======================
// MassTransit / RabbitMQ
// =======================
builder.Services.AddBus(builder.Configuration);

// =======================
// JWT
// =======================
string? jwtKeyRaw =
    builder.Configuration["Jwt:SymmetricSecurityKey"] ??
    builder.Configuration["Jwt__SymmetricSecurityKey"] ??
    builder.Configuration["Jwt:SymmetricKey"] ??
    builder.Configuration["Jwt__SymmetricKey"] ??
    builder.Configuration["JWT:Secret"] ??
    builder.Configuration["Jwt:Key"];

if (string.IsNullOrWhiteSpace(jwtKeyRaw))
    throw new InvalidOperationException(
        "A chave JWT não foi informada no Catalog API.");

byte[] jwtKeyBytes =
    IsBase64(jwtKeyRaw)
        ? Convert.FromBase64String(jwtKeyRaw.Trim())
        : Encoding.UTF8.GetBytes(jwtKeyRaw);

// =======================
// Authentication & Authorization
// =======================
builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(jwtKeyBytes),
            ValidateIssuer = false,
            ValidateAudience = false,
            ClockSkew = TimeSpan.Zero,
            RoleClaimType = ClaimTypes.Role
        };

        options.RequireHttpsMetadata = false;
        options.SaveToken = true;
    });

builder.Services.AddAuthorization();

// =======================
// Swagger
// =======================
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerDocumentation();

// =======================
// Build app
// =======================
var app = builder.Build();

// =======================
// Middleware
// =======================
app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

await app.RunAsync();


// =======================
// Helpers
// =======================
static bool IsBase64(string value)
{
    if (string.IsNullOrWhiteSpace(value)) return false;

    value = value.Trim();
    if (value.Length % 4 != 0) return false;

    foreach (var c in value)
    {
        bool ok =
            (c >= 'A' && c <= 'Z') ||
            (c >= 'a' && c <= 'z') ||
            (c >= '0' && c <= '9') ||
            c == '+' || c == '/' || c == '=';

        if (!ok) return false;
    }
    return true;
}












































//using catalog_api.Domain.Services;
//using catalog_api.Infra.Ef;
//using catalog_api.Interface.Configuration;
//using catalog_api.Messaging;
//using Microsoft.AspNetCore.Authentication.JwtBearer;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.IdentityModel.Tokens;
//using System.Security.Claims;
//using System.Text;

//var builder = WebApplication.CreateBuilder(args);

//builder.Services.AddControllers();

//string? connFromSection = builder.Configuration["ConnectionStrings:Default"];
//string? connFromGet = builder.Configuration.GetConnectionString("Default");
//string? connectionString = connFromSection ?? connFromGet;
//if (string.IsNullOrWhiteSpace(connectionString))
//    throw new InvalidOperationException("Connection string 'ConnectionStrings:Default' não encontrada. Garanta ConnectionStrings__Default.");

////builder.Services.AddDbContext<CatalogDbContext>(options =>
////{
////    options.UseSqlServer(connectionString, sql => sql.EnableRetryOnFailure(5, TimeSpan.FromSeconds(10), null));
////});

//builder.Services.AddBus(builder.Configuration);

//string? jwtKeyRaw =
//    builder.Configuration["Jwt:SymmetricSecurityKey"] ??
//    builder.Configuration["Jwt__SymmetricSecurityKey"] ??
//    builder.Configuration["Jwt:SymmetricKey"] ??
//    builder.Configuration["Jwt__SymmetricKey"] ??
//    builder.Configuration["JWT:Secret"] ??
//    builder.Configuration["Jwt:Key"];
//if (string.IsNullOrWhiteSpace(jwtKeyRaw))
//    throw new InvalidOperationException("A chave JWT não foi informada no CatalogAPI.");
//byte[] jwtKeyBytes = IsBase64(jwtKeyRaw) ? Convert.FromBase64String(jwtKeyRaw.Trim()) : Encoding.UTF8.GetBytes(jwtKeyRaw);

//builder.Services.AddAuthentication(options =>
//{
//    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
//    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
//})
//.AddJwtBearer(options =>
//{
//    options.TokenValidationParameters = new TokenValidationParameters
//    {
//        ValidateIssuerSigningKey = true,
//        IssuerSigningKey = new SymmetricSecurityKey(jwtKeyBytes),
//        ValidateIssuer = false,
//        ValidateAudience = false,
//        ClockSkew = TimeSpan.Zero,
//        RoleClaimType = ClaimTypes.Role
//    };
//    options.RequireHttpsMetadata = false;
//    options.SaveToken = true;
//});

//builder.Services.AddAuthorization();

//builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerDocumentation();

//builder.Services.AddScoped<CatalogService>();

//var app = builder.Build();

//using (var scope = app.Services.CreateScope())
//{
//    var db = scope.ServiceProvider.GetRequiredService<CatalogDbContext>();
//    var pending = await db.Database.GetPendingMigrationsAsync();
//    if (pending.Any()) await db.Database.MigrateAsync();
//    else await db.Database.EnsureCreatedAsync();
//}

//app.UseSwagger();
//app.UseSwaggerUI();

//app.UseAuthentication();
//app.UseAuthorization();

//app.MapControllers();

//await app.RunAsync();

//static bool IsBase64(string value)
//{
//    if (string.IsNullOrWhiteSpace(value)) return false;
//    value = value.Trim();
//    if (value.Length % 4 != 0) return false;
//    foreach (var c in value)
//    {
//        bool ok = (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9') || c == '+' || c == '/' || c == '=';
//        if (!ok) return false;
//    }
//    return true;
//}

