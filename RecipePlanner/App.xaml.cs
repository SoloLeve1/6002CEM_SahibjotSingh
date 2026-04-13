using RecipePlanner.Interfaces;
using RecipePlanner.ViewModels;
using RecipePlanner.Views;

namespace RecipePlanner;

public partial class App : Application
{
    private readonly IAuthService     _authService;
    private readonly IServiceProvider _services;

    public App(IAuthService authService, IServiceProvider services)
    {
        InitializeComponent();
        _authService = authService;
        _services    = services;
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        // Check session synchronously on startup
        var isLoggedIn = CheckSession();
        Page startPage = isLoggedIn
            ? new AppShell()
            : new NavigationPage(new LoginPage(_services.GetRequiredService<LoginViewModel>()));
        return new Window(startPage);
    }

    private bool CheckSession()
    {
        // Quick sync check – if uid pref exists assume logged in; ViewModel will verify
        var uid = Preferences.Get("auth_uid", string.Empty);
        if (string.IsNullOrEmpty(uid)) return false;
        // Restore CurrentUser so services have a user immediately
        _ = _authService.IsLoggedInAsync();
        return true;
    }
}
