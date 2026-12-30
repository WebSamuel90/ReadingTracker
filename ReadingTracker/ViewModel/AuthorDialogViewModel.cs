using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace ReadingTracker.Presentation.ViewModel;

public partial class AuthorDialogViewModel : ObservableObject
{
    [ObservableProperty]
    private string _firstName = string.Empty;
    [ObservableProperty]
    private string? _lastName;
    [ObservableProperty]
    private DateTime? _birthDate;
    [ObservableProperty]
    private DateTime? _deathDate;
    [ObservableProperty]
    private string? _errorMessage;

    public event EventHandler<bool>? RequestClose;

    [RelayCommand]
    private void Save()
    {
        if (string.IsNullOrWhiteSpace(FirstName))
        {
            ErrorMessage = "The first name cannot be empty";
            return;
        }

        var newFirstName = FirstName.Trim();
        if (newFirstName.Length > 100)
        {
            ErrorMessage = $"The first name cannot be more than {100} characters.";
            return;
        }

        var newLastName = LastName?.Trim();
        if (newLastName?.Length > 100)
        {
            ErrorMessage = $"The last name cannot be more than {100} characters.";
            return;
        }

        if (BirthDate > DateTime.Today)
        {
            ErrorMessage = $"The birth date cannot be in the future.";
            return;
        }

        if (DeathDate > DateTime.Today)
        {
            ErrorMessage = $"The death date cannot be in the future.";
            return;
        }

        if (BirthDate != null && DeathDate != null && DeathDate < BirthDate)
        {
            ErrorMessage = $"The death date cannot be before birth date.";
            return;
        }

        ErrorMessage = string.Empty;

        FirstName = newFirstName;
        LastName = string.IsNullOrWhiteSpace(newLastName) ? null : newLastName;

        RequestClose?.Invoke(this, true);
    }

    [RelayCommand]
    private void Cancel()
    {
        RequestClose?.Invoke(this, false);
    }
}
