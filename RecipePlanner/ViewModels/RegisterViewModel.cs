using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RecipePlanner.Interfaces;
using RecipePlanner.Views;

namespace RecipePlanner.ViewModels;

public partial class RegisterViewModel : BaseViewModel
{
    private readonly IAuthService     _authService;
    private readonly IServiceProvider _services;

    public RegisterViewModel(IAuthService authService, IServiceProvider services)
    {
        _authService = authService;
        _services    = services;
        Title = "Create Account";
    }

    [ObservableProperty] private string _displayName     = string.Empty;
    [ObservableProperty] private string _email           = string.Empty;
    [ObservableProperty] private string _password        = string.Empty;
    [ObservableProperty] private string _confirmPassword = string.Empty;

    [RelayCommand]
    private async Task RegisterAsync()
    {
        if (string.IsNullOrWhiteSpace(DisplayName) || string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
        { ShowError("All fields are required."); return; }
        if (Password != ConfirmPassword)
        { ShowError("Passwords do not match."); return; }
        if (Password.Length < 6)
        { ShowError("Password must be at least 6 characters."); return; }

        await ExecuteAsync(async () =>
        {
            var (success, message) = await _authService.RegisterAsync(Email, Password, DisplayName);
            if (success)
                Application.Current!.Windows[0].Page = new AppShell();
            else
                ShowError(message);
        });
    }

    [RelayCommand]
    private void GoToLogin()
    {
        var vm = _services.GetRequiredService<LoginViewModel>();
        Application.Current!.Windows[0].Page = new NavigationPage(new LoginPage(vm));
    }
}
