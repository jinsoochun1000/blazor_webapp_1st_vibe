using Microsoft.EntityFrameworkCore;
using KmsSystem.Server.Data.Context;
using KmsSystem.Server.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. Database Context (Oracle 21c XE)
var connectionString = builder.Configuration.GetConnectionString("OracleDbContext");
if (string.IsNullOrWhiteSpace(connectionString))
    throw new InvalidOperationException(
        "Connection string 'OracleDbContext' is not configured. " +
        "Set it via 'dotnet user-secrets set \"ConnectionStrings:OracleDbContext\" \"...\"' or the environment variable 'ConnectionStrings__OracleDbContext'.");

builder.Services.AddDbContext<KmsDbContext>(options =>
{
    options.UseOracle(connectionString, oracleOptions =>
    {
        // Oracle 21c SQL 호환성
        oracleOptions.UseOracleSQLCompatibility(OracleSQLCompatibility.DatabaseVersion21);
    });
});

// 2. 비즈니스 서비스 DI 등록
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ICommonCodeService, CommonCodeService>();

// 3. CORS 정책 구성 (Blazor WASM 클라이언트 연동)
builder.Services.AddCors(options =>
{
    options.AddPolicy("BlazorCorsPolicy", policy =>
    {
        policy.SetIsOriginAllowed(origin =>
              {
                  if (string.IsNullOrEmpty(origin)) return false;
                  var uri = new Uri(origin);
                  return uri.Host.Equals("localhost", StringComparison.OrdinalIgnoreCase) ||
                         uri.Host.Equals("127.0.0.1", StringComparison.OrdinalIgnoreCase);
              })
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

// 4. Controllers 및 JSON 직렬화 옵션
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
        options.JsonSerializerOptions.DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;
    });

// 5. OpenAPI
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
else
{
    app.UseHttpsRedirection();
}

app.UseCors("BlazorCorsPolicy");

app.UseAuthorization();

app.MapControllers();

app.Run();
