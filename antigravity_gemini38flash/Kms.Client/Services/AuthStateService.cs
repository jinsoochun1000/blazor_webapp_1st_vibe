using System.Text.Json;
using Microsoft.JSInterop;
using Kms.Shared.Models;

namespace Kms.Client.Services;

public class AuthStateService
{
    private readonly IJSRuntime _jsRuntime;
    private const string UserStorageKey = "kms_user";
    private const string TokenStorageKey = "kms_token";

    public UserProfileDto? CurrentUser { get; private set; }
    public string? Token { get; private set; }
    public bool IsLoggedIn => CurrentUser != null && !string.IsNullOrEmpty(CurrentUser.UserId);
    public bool IsInitialized { get; private set; }

    public event Action? OnChange;

    public AuthStateService(IJSRuntime jsRuntime)
    {
        _jsRuntime = jsRuntime;
    }

    public async Task InitializeAsync()
    {
        if (IsInitialized) return;

        try
        {
            var userJson = await _jsRuntime.InvokeAsync<string?>("localStorage.getItem", UserStorageKey);
            Token = await _jsRuntime.InvokeAsync<string?>("localStorage.getItem", TokenStorageKey);

            if (!string.IsNullOrEmpty(userJson))
            {
                CurrentUser = JsonSerializer.Deserialize<UserProfileDto>(userJson);
            }
        }
        catch
        {
            CurrentUser = null;
            Token = null;
        }
        finally
        {
            IsInitialized = true;
            NotifyStateChanged();
        }
    }

    public async Task LoginAsync(UserProfileDto user, string token)
    {
        CurrentUser = user;
        Token = token;

        try
        {
            var userJson = JsonSerializer.Serialize(user);
            await _jsRuntime.InvokeVoidAsync("localStorage.setItem", UserStorageKey, userJson);
            await _jsRuntime.InvokeVoidAsync("localStorage.setItem", TokenStorageKey, token);
        }
        catch
        {
            // Ignore localStorage errors in restricted environments
        }

        NotifyStateChanged();
    }

    public async Task LogoutAsync()
    {
        CurrentUser = null;
        Token = null;

        try
        {
            await _jsRuntime.InvokeVoidAsync("localStorage.removeItem", UserStorageKey);
            await _jsRuntime.InvokeVoidAsync("localStorage.removeItem", TokenStorageKey);
        }
        catch
        {
            // Ignore localStorage errors
        }

        NotifyStateChanged();
    }

    private void NotifyStateChanged() => OnChange?.Invoke();
}
