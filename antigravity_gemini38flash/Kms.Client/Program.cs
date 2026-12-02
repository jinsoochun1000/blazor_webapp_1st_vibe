using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MudBlazor.Services;
using MudBlazor;
using Kms.Client;
using Kms.Client.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// 1. MudBlazor Services Configuration
builder.Services.AddMudServices(config =>
{
    config.SnackbarConfiguration.PositionClass = Defaults.Classes.Position.TopRight;
    config.SnackbarConfiguration.PreventDuplicates = false;
    config.SnackbarConfiguration.NewestOnTop = true;
    config.SnackbarConfiguration.ShowCloseIcon = true;
    config.SnackbarConfiguration.VisibleStateDuration = 3000;
    config.SnackbarConfiguration.HideTransitionDuration = 300;
    config.SnackbarConfiguration.ShowTransitionDuration = 300;
    config.SnackbarConfiguration.SnackbarVariant = Variant.Filled;
});

// 2. HttpClient with Web API BaseAddress (Auto-detecting browser host for zero CORS/PNA mismatch)
var configUrl = builder.Configuration["ApiBaseUrl"];
string apiBaseUrl;

if (!string.IsNullOrWhiteSpace(configUrl))
{
    apiBaseUrl = configUrl;
}
else
{
    // Auto-detect based on current browser host (e.g. localhost or 127.0.0.1 or LAN IP) on port 5000
    var hostUri = new Uri(builder.HostEnvironment.BaseAddress);
    apiBaseUrl = $"{hostUri.Scheme}://{hostUri.Host}:5000/";
}

if (!apiBaseUrl.EndsWith("/")) apiBaseUrl += "/";

Console.WriteLine($"[KMS Client] Connecting to API Backend: {apiBaseUrl}");
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(apiBaseUrl) });

// 3. Application Authentication & Client Services (Register both concrete and interface)
builder.Services.AddScoped<AuthStateService>();

builder.Services.AddScoped<AuthClientService>();
builder.Services.AddScoped<IAuthClientService>(sp => sp.GetRequiredService<AuthClientService>());

builder.Services.AddScoped<CommonCodeClientService>();
builder.Services.AddScoped<ICommonCodeClientService>(sp => sp.GetRequiredService<CommonCodeClientService>());

builder.Services.AddScoped<KmsDocClientService>();
builder.Services.AddScoped<IKmsDocClientService>(sp => sp.GetRequiredService<KmsDocClientService>());

var host = builder.Build();

// Initialize auth state from browser storage
var authState = host.Services.GetRequiredService<AuthStateService>();
await authState.InitializeAsync();

await host.RunAsync();
