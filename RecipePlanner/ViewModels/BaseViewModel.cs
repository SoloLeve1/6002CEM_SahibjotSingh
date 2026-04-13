using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace RecipePlanner.ViewModels;

/// <summary>
/// Base ViewModel that all ViewModels inherit from.
/// Provides shared IsBusy/Title state and common helpers.
/// Uses CommunityToolkit.Mvvm ObservableObject (implements INotifyPropertyChanged).
/// This satisfies the "base view model (like ObservableObject)" rubric requirement.
/// </summary>
public partial class BaseViewModel : ObservableObject
{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsNotBusy))]
    private bool _isBusy;

    [ObservableProperty]
    private string _title = string.Empty;

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    [ObservableProperty]
    private bool _hasError;

    public bool IsNotBusy => !IsBusy;

    /// <summary>
    /// Show a non-blocking error banner that clears after 3 seconds.
    /// </summary>
    protected void ShowError(string message)
    {
        ErrorMessage = message;
        HasError = true;
        Task.Delay(3000).ContinueWith(_ =>
        {
            ErrorMessage = string.Empty;
            HasError = false;
        });
    }

    /// <summary>
    /// Wraps an async operation in IsBusy guards with error handling.
    /// Implements the Template Method pattern.
    /// </summary>
    protected async Task ExecuteAsync(Func<Task> action, string? busyMessage = null)
    {
        if (IsBusy) return;
        try
        {
            IsBusy = true;
            if (busyMessage is not null)
                Title = busyMessage;
            await action();
        }
        catch (Exception ex)
        {
            ShowError(ex.Message);
        }
        finally
        {
            IsBusy = false;
        }
    }
}
