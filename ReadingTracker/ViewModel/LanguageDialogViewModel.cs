using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace ReadingTracker.Presentation.ViewModel;

public partial class LanguageDialogViewModel : ObservableObject
{
    [ObservableProperty]
    private string _name = string.Empty;
    [ObservableProperty]
    private string? _errorMessage;
    public event EventHandler<bool>? RequestClose;

    [RelayCommand]
    private void Save()
    {
        if (string.IsNullOrWhiteSpace(Name))
        {
            ErrorMessage = "The language name cannot be empty";
            return;
        }

        var newName = Name.Trim();
        if (newName.Length > 50)
        {
            ErrorMessage = "The language name cannot be more than 50 characters";
            return;
        }

        ErrorMessage = string.Empty;
        Name = newName;

        RequestClose?.Invoke(this, true);
    }

    [RelayCommand]
    private void Cancel()
    {
        RequestClose?.Invoke(this, false);
    }
}
