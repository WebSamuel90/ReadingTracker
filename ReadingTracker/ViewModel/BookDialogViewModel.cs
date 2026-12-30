using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ReadingTracker.Domain;

namespace ReadingTracker.Presentation.ViewModel;

public partial class BookDialogViewModel : ObservableObject
{
    [ObservableProperty]
    private string _title = string.Empty;
    [ObservableProperty]
    private string? _ISBN;
    [ObservableProperty]
    private string? _publishedYear;
    [ObservableProperty]
    private string? _pages;
    [ObservableProperty]
    private string? _seriesPart;
    [ObservableProperty]
    private int? _rating;
    [ObservableProperty]
    private ReadingStatus _readingStatus;
    [ObservableProperty]
    private Language? _selectedLanguage;
    [ObservableProperty]
    private Series? _selectedSeries;
    [ObservableProperty]
    private List<Author> _selectedAuthors = [];
    [ObservableProperty]
    private List<Genre> _selectedGenres = [];
    [ObservableProperty]
    private List<Language> _languages = [];
    [ObservableProperty]
    private List<Series> _series = [];
    [ObservableProperty]
    private List<Author> _authors = [];
    [ObservableProperty]
    private List<Genre> _genres = [];
    [ObservableProperty]
    private ReadingStatus[] _readingStatuses = Enum.GetValues<ReadingStatus>();
    [ObservableProperty]
    private string? _errorMessage;

    public event EventHandler<bool>? RequestClose;

    [RelayCommand]
    private void Save()
    {
        if (string.IsNullOrWhiteSpace(Title))
        {
            ErrorMessage = "The title cannot be empty.";
            return;
        }

        if (Title.Trim().Length > 300)
        {
            ErrorMessage = "The title cannot be more than 300 characters.";
            return;
        }

        var isbn = ISBN?.Trim().Replace("-", "").Replace(" ", "");

        if (!string.IsNullOrEmpty(isbn) &&
            (isbn.Length != 10 && isbn.Length != 13))
        {
            ErrorMessage = "ISBN must contain 10 or 13 characters.";
            return;
        }

        if (SelectedLanguage == null)
        {
            ErrorMessage = "Please select a language.";
            return;
        }

        if (SelectedAuthors.Count == 0)
        {
            ErrorMessage = "Please select at least one author.";
            return;
        }

        if (!string.IsNullOrWhiteSpace(PublishedYear) &&
            (!int.TryParse(PublishedYear, out var year) ||
             year < 1 || year > DateTime.Today.Year))
        {
            ErrorMessage = "Please enter a valid publication year.";
            return;
        }

        if (!string.IsNullOrWhiteSpace(Pages) &&
            (!int.TryParse(Pages, out var pages) || pages < 1))
        {
            ErrorMessage = "Please enter a valid number of pages.";
            return;
        }

        if (SelectedSeries != null &&
            !string.IsNullOrWhiteSpace(SeriesPart) &&
            (!decimal.TryParse(SeriesPart, out var part) ||
             part <= 0 || part > 9999.99m ||
             decimal.Round(part, 2) != part))
        {
            ErrorMessage = "Please enter a valid series part with at most two decimals.";
            return;
        }

        if (Rating is < 1 or > 5)
        {
            ErrorMessage = "Rating must be between 1 and 5.";
            return;
        }

        Title = Title.Trim();
        ISBN = string.IsNullOrEmpty(isbn) ? null : isbn;

        PublishedYear = string.IsNullOrWhiteSpace(PublishedYear)
            ? null : PublishedYear.Trim();

        Pages = string.IsNullOrWhiteSpace(Pages)
            ? null : Pages.Trim();

        SeriesPart = SelectedSeries == null ||
                     string.IsNullOrWhiteSpace(SeriesPart)
            ? null : SeriesPart.Trim();

        ErrorMessage = string.Empty;

        RequestClose?.Invoke(this, true);
    }

    [RelayCommand]
    private void Cancel()
    {
        RequestClose?.Invoke(this, false);
    }
}
