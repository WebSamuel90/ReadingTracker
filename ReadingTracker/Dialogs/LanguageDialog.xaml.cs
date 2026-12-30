using ReadingTracker.Presentation.ViewModel;
using System.Windows;

namespace ReadingTracker.Presentation.Dialogs;

/// <summary>
/// Interaction logic for LanguageDialog.xaml
/// </summary>
public partial class LanguageDialog : Window
{
    public LanguageDialog(LanguageDialogViewModel viewModel, string title)
    {
        InitializeComponent();

        DataContext = viewModel;
        Title = title;

        viewModel.RequestClose += OnRequestClose;

        Loaded += (_, _) => NameTextBox.Focus();
        Closed += (_, _) => viewModel.RequestClose -= OnRequestClose;
    }

    private void OnRequestClose(object? sender, bool result)
    {
        DialogResult = result;
    }
}
