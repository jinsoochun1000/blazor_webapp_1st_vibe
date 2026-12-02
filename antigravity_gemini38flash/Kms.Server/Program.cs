using Microsoft.EntityFrameworkCore;
using Kms.Server.Data;
using Kms.Server.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. Database Configuration (Oracle 21c XE via EF Core 10)
var connectionString = builder.Configuration.GetConnectionString("OracleConnection");
if (string.IsNullOrWhiteSpace(connectionString))
    throw new InvalidOperationException(
        "Connection string 'OracleConnection' is not configured. " +
        "Set it via 'dotnet user-secrets set \"ConnectionStrings:OracleConnection\" \"...\"' or the environment variable 'ConnectionStrings__OracleConnection'.");

builder.Services.AddDbContext<KmsDbContext>(options =>
{
    options.UseOracle(connectionString, oracleOptions =>
    {
        oracleOptions.UseOracleSQLCompatibility(OracleSQLCompatibility.DatabaseVersion21);
    });
});

// 2. Application Services DI
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ICommonCodeService, CommonCodeService>();
builder.Services.AddScoped<IKmsDocService, KmsDocService>();

// 3. CORS Configuration for Blazor WebAssembly Client
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAllBlazorOrigins", policy =>
    {
        policy.SetIsOriginAllowed(_ => true)
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// 4. Controllers & JSON serialization
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
        options.JsonSerializerOptions.DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;
    });

// 5. OpenAPI
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Support Chrome Private Network Access (PNA) between localhost and 127.0.0.1
app.Use(async (context, next) =>
{
    if (context.Request.Headers.ContainsKey("Access-Control-Request-Private-Network"))
    {
        context.Response.Headers.Append("Access-Control-Allow-Private-Network", "true");
    }

    if (context.Request.Method == "OPTIONS")
    {
        context.Response.Headers.Append("Access-Control-Allow-Origin", context.Request.Headers.Origin.ToString());
        context.Response.Headers.Append("Access-Control-Allow-Methods", "GET, POST, PUT, DELETE, OPTIONS");
        context.Response.Headers.Append("Access-Control-Allow-Headers", "*");
        context.Response.StatusCode = 200;
        await context.Response.CompleteAsync();
        return;
    }

    await next();
});

app.UseCors("AllowAllBlazorOrigins");

app.UseAuthorization();

app.MapControllers();

app.Run();
