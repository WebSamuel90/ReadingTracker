using ReadingTracker.Presentation.ViewModel;
using System.Windows;

namespace ReadingTracker;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        var viewModel = new MainWindowViewModel();
        DataContext = viewModel;

        Loaded += async (_, _) =>
        await viewModel.NavigateToBooksCommand.ExecuteAsync(null);
    }
}