using Kms.Server.Data;
using Kms.Server.Services;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// 1. Serilog 로깅 설정 (rules.md 표준 준수)
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .CreateLogger();

builder.Host.UseSerilog();

// 2. 서비스 등록
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();

// 3. Oracle EF Core DbContext 설정 (rules.md 준수)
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

// 4. 비즈니스 서비스 등록
builder.Services.AddScoped<ICommonCodeService, CommonCodeService>();

// 5. CORS 설정 (Blazor WASM 클라이언트와의 통신 원활)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// 6. 데이터베이스 초기화 및 기본 공통코드 시딩
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var logger = services.GetRequiredService<ILogger<Program>>();
    try
    {
        var context = services.GetRequiredService<KmsDbContext>();
        await DbInitializer.InitializeAsync(context, logger);
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "애플리케이션 시작 시 Oracle DB 초기화 실패: {Message}", ex.Message);
    }
}

// 7. HTTP 파이프라인 구성
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(options =>
    {
        options.WithTitle("KMS 지식관리 시스템 API Reference")
               .WithTheme(ScalarTheme.Moon);
    });
}

app.UseCors("AllowAll");

// Blazor WASM 호스팅 지원
app.UseBlazorFrameworkFiles();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthorization();

app.MapControllers();
app.MapFallbackToFile("index.html");

app.Run();
