using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace ReadingTracker.Presentation.ViewModel;

public partial class NameDialogViewModel : ObservableObject
{
    private readonly int _maxLength;

    public NameDialogViewModel(int maxLength)
    {
        _maxLength = maxLength;
    }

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
            ErrorMessage = "The name cannot be empty.";
            return;
        }

        var newName = Name.Trim();
        if (newName.Length > _maxLength)
        {
            ErrorMessage = $"The name cannot be more than {_maxLength} characters.";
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
