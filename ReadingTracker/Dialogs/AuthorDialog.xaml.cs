using ReadingTracker.Presentation.ViewModel;
using System.Windows;

namespace ReadingTracker.Presentation.Dialogs;

public partial class AuthorDialog : Window
{
    public AuthorDialog(AuthorDialogViewModel viewModel, string title)
    {
        InitializeComponent();

        DataContext = viewModel;
        Title = title;

        viewModel.RequestClose += OnRequestClose;

        Loaded += (_, _) => FirstNameTextBox.Focus();
        Closed += (_, _) => viewModel.RequestClose -= OnRequestClose;
    }

    private void OnRequestClose(object? sender, bool result)
    {
        DialogResult = result;
    }
}