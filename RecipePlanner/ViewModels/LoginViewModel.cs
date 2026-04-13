using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RecipePlanner.Interfaces;
using RecipePlanner.Views;

namespace RecipePlanner.ViewModels;

public partial class LoginViewModel : BaseViewModel
{
    private readonly IAuthService     _authService;
    private readonly IServiceProvider _services;

    public LoginViewModel(IAuthService authService, IServiceProvider services)
    {
        _authService = authService;
        _services    = services;
        Title = "Sign In";
    }

    [ObservableProperty] private string _email    = string.Empty;
    [ObservableProperty] private string _password = string.Empty;

    [RelayCommand]
    private async Task LoginAsync()
    {
        if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
        {
            ShowError("Please enter your email and password.");
            return;
        }
        await ExecuteAsync(async () =>
        {
            var (success, message) = await _authService.LoginAsync(Email, Password);
            if (success)
                NavigateToShell();
            else
                ShowError(message);
        });
    }

    [RelayCommand]
    private void GoToRegister()
    {
        var vm   = _services.GetRequiredService<RegisterViewModel>();
        Application.Current!.Windows[0].Page = new NavigationPage(new RegisterPage(vm));
    }

    private static void NavigateToShell() =>
        Application.Current!.Windows[0].Page = new AppShell();
}
