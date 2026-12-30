using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace ReadingTracker.Presentation.ViewModel;

public partial class MainWindowViewModel : ObservableObject
{
    [ObservableProperty]
    private ObservableObject? _currentViewModel;

    public LanguagesViewModel LanguagesViewModel { get; }

    public MainWindowViewModel()
    {
        LanguagesViewModel = new LanguagesViewModel();
    }

    [RelayCommand]
    private async Task NavigateToLanguages()
    {
        await LanguagesViewModel.InitializeAsync();
        CurrentViewModel = LanguagesViewModel;
    }

}
