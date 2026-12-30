using ReadingTracker.Domain;
using ReadingTracker.Presentation.ViewModel;
using System.Windows;
using System.Windows.Controls;

namespace ReadingTracker.Presentation.Dialogs;

public partial class BookDialog : Window
{
    private readonly BookDialogViewModel _viewModel;
    private bool _initializing = true;

    public BookDialog(BookDialogViewModel viewModel, string title)
    {
        _viewModel = viewModel;

        InitializeComponent();

        RatingComboBox.ItemsSource = Enumerable.Range(1, 5);

        DataContext = viewModel;
        Title = title;

        viewModel.RequestClose += OnRequestClose;

        Loaded += (_, _) =>
        {
            foreach (var author in viewModel.Authors)
            {
                if (viewModel.SelectedAuthors.Any(a => a.Id == author.Id))
                {
                    AuthorsListBox.SelectedItems.Add(author);
                }
            }

            foreach (var genre in viewModel.Genres)
            {
                if (viewModel.SelectedGenres.Any(g => g.Id == genre.Id))
                {
                    GenresListBox.SelectedItems.Add(genre);
                }
            }

            _initializing = false;
            TitleTextBox.Focus();
        };

        Closed += (_, _) => viewModel.RequestClose -= OnRequestClose;
    }

    private void Authors_SelectionChanged(
        object sender, SelectionChangedEventArgs e)
    {
        if (_initializing) return;

        _viewModel.SelectedAuthors = AuthorsListBox.SelectedItems
            .Cast<Author>()
            .ToList();
    }

    private void Genres_SelectionChanged(
        object sender, SelectionChangedEventArgs e)
    {
        if (_initializing) return;

        _viewModel.SelectedGenres = GenresListBox.SelectedItems
            .Cast<Genre>()
            .ToList();
    }

    private void ClearSeries_Click(object sender, RoutedEventArgs e)
    {
        _viewModel.SelectedSeries = null;
        _viewModel.SeriesPart = null;
    }

    private void ClearRating_Click(object sender, RoutedEventArgs e)
    {
        _viewModel.Rating = null;
    }

    private void OnRequestClose(object? sender, bool result)
    {
        DialogResult = result;
    }
}