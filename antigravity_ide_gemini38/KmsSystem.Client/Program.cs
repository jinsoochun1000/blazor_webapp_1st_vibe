using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MudBlazor.Services;
using KmsSystem.Client;
using KmsSystem.Client.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// 1. MudBlazor 서비스 등록
builder.Services.AddMudServices(config =>
{
    config.SnackbarConfiguration.PositionClass = MudBlazor.Defaults.Classes.Position.TopRight;
    config.SnackbarConfiguration.PreventDuplicates = false;
    config.SnackbarConfiguration.NewestOnTop = true;
    config.SnackbarConfiguration.ShowCloseIcon = true;
    config.SnackbarConfiguration.VisibleStateDuration = 3000;
    config.SnackbarConfiguration.HideTransitionDuration = 300;
    config.SnackbarConfiguration.ShowTransitionDuration = 300;
    config.SnackbarConfiguration.SnackbarVariant = MudBlazor.Variant.Filled;
});

// 2. HttpClient 설정 (HTTP/HTTPS 호환 및 appsettings.json ApiBaseUrl 연동)
var configuredUrl = builder.Configuration["ApiBaseUrl"];
string targetApiUrl;

if (builder.HostEnvironment.BaseAddress.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
{
    // 브라우저가 HTTPS로 열렸을 때 HTTP API 호출 시 Mixed Content 차단 발생 방지
    targetApiUrl = (!string.IsNullOrWhiteSpace(configuredUrl) && configuredUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
        ? configuredUrl
        : "https://localhost:7016/";
}
else
{
    targetApiUrl = (!string.IsNullOrWhiteSpace(configuredUrl) && configuredUrl.StartsWith("http://", StringComparison.OrdinalIgnoreCase))
        ? configuredUrl
        : "http://localhost:5152/";
}

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(targetApiUrl) });

// 3. 비즈니스 클라이언트 서비스 DI 등록
builder.Services.AddScoped<IAuthClientService, AuthClientService>();
builder.Services.AddScoped<ICommonCodeClientService, CommonCodeClientService>();

var host = builder.Build();

// 4. 세션 초기화
var authService = host.Services.GetRequiredService<IAuthClientService>();
await authService.InitializeAsync();

await host.RunAsync();
