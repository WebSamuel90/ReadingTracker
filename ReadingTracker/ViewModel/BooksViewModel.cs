using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using ReadingTracker.Domain;
using ReadingTracker.Infrastructure.Model;
using ReadingTracker.Presentation.Dialogs;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows;

namespace ReadingTracker.Presentation.ViewModel;

public partial class BooksViewModel : ObservableObject
{

    [ObservableProperty]
    private ObservableCollection<Book> _books = [];

    [ObservableProperty]
    private string _searchText = string.Empty;

    [ObservableProperty]
    private string _selectedStatusFilter = "All";

    public List<string> StatusFilters { get; } =
    [
        "All",
        .. Enum.GetNames<ReadingStatus>()
    ];
    public async Task LoadBooksAsync()
    {
        await using var context = new ReadingTrackerContext();

        var query = context.Books
            .AsNoTracking()
            .Include(b => b.Language)
            .Include(b => b.Series)
            .Include(b => b.Authors)
            .Include(b => b.Genres)
            .AsSplitQuery();

        if (!string.IsNullOrWhiteSpace(SearchText))
        {
            var search = SearchText.Trim();

            query = query.Where(b =>
                b.Title.Contains(search) ||
                b.Authors.Any(a =>
                    (a.FirstName + " " + (a.LastName ?? ""))
                        .Contains(search)));
        }

        if (Enum.TryParse<ReadingStatus>(
            SelectedStatusFilter, out var status))
        {
            query = query.Where(b => b.ReadingStatus == status);
        }

        var books = await query
            .OrderBy(b => b.Series == null)
            .ThenBy(b => b.Series!.Name)
            .ThenBy(b => b.SeriesPart)
            .ThenBy(b => b.Title)
            .ToListAsync();

        Books = new ObservableCollection<Book>(books);
    }

    public async Task InitializeAsync()
    {
        await LoadBooksAsync();
    }

    [RelayCommand]
    private async Task CreateBook()
    {
        try
        {
            await using var context = new ReadingTrackerContext();

            var viewModel = new BookDialogViewModel
            {
                Languages = await context.Languages
                    .OrderBy(l => l.Name)
                    .ToListAsync(),

                Series = await context.Series
                    .OrderBy(s => s.Name)
                    .ToListAsync(),

                Authors = await context.Authors
                    .OrderBy(a => a.LastName)
                    .ThenBy(a => a.FirstName)
                    .ToListAsync(),

                Genres = await context.Genres
                    .OrderBy(g => g.Name)
                    .ToListAsync(),

                ReadingStatus = ReadingStatus.WantToRead
            };

            var dialog = new BookDialog(viewModel, "Add book")
            {
                Owner = Application.Current.MainWindow
            };

            if (dialog.ShowDialog() != true) return;

            if (viewModel.ISBN != null &&
                await context.Books.AnyAsync(b => b.ISBN == viewModel.ISBN))
            {
                MessageBox.Show(
                    "A book with this ISBN already exists.",
                    "Duplicate ISBN",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );
                return;
            }

            var newBook = new Book
            {
                Title = viewModel.Title,
                ISBN = viewModel.ISBN,

                PublishedYear = viewModel.PublishedYear != null
                    ? int.Parse(viewModel.PublishedYear)
                    : null,

                Pages = viewModel.Pages != null
                    ? int.Parse(viewModel.Pages)
                    : null,

                SeriesPart = viewModel.SeriesPart != null
                    ? decimal.Parse(viewModel.SeriesPart)
                    : null,

                Rating = viewModel.Rating,
                ReadingStatus = viewModel.ReadingStatus,

                LanguageId = viewModel.SelectedLanguage!.Id,
                SeriesId = viewModel.SelectedSeries?.Id,

                Authors = viewModel.SelectedAuthors.ToList(),
                Genres = viewModel.SelectedGenres.ToList()
            };

            context.Books.Add(newBook);

            await context.SaveChangesAsync();
            await LoadBooksAsync();
        }
        catch (DbUpdateException ex)
        {
            Debug.WriteLine(ex);
            MessageBox.Show(
                "Unable to save changes to the database. Please try again.",
                "Save failed",
                MessageBoxButton.OK,
                MessageBoxImage.Error
            );
        }
        catch (SqlException ex)
        {
            Debug.WriteLine(ex);
            MessageBox.Show(
                "A database error occurred. Please try again.",
                "Database error",
                MessageBoxButton.OK,
                MessageBoxImage.Error
            );
        }
    }

    [RelayCommand]
    private async Task EditBook(Book book)
    {
        try
        {
            await using var context = new ReadingTrackerContext();

            var bookToEdit = await context.Books
                .Include(b => b.Authors)
                .Include(b => b.Genres)
                .FirstOrDefaultAsync(b => b.Id == book.Id);

            if (bookToEdit == null)
            {
                MessageBox.Show(
                    "The selected book no longer exists.",
                    "Book not found",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );
                return;
            }

            var viewModel = new BookDialogViewModel
            {
                Languages = await context.Languages
                    .OrderBy(l => l.Name)
                    .ToListAsync(),

                Series = await context.Series
                    .OrderBy(s => s.Name)
                    .ToListAsync(),

                Authors = await context.Authors
                    .OrderBy(a => a.LastName)
                    .ThenBy(a => a.FirstName)
                    .ToListAsync(),

                Genres = await context.Genres
                    .OrderBy(g => g.Name)
                    .ToListAsync(),

                Title = bookToEdit.Title,
                ISBN = bookToEdit.ISBN,
                PublishedYear = bookToEdit.PublishedYear?.ToString(),
                Pages = bookToEdit.Pages?.ToString(),
                SeriesPart = bookToEdit.SeriesPart?.ToString(),
                Rating = bookToEdit.Rating,
                ReadingStatus = bookToEdit.ReadingStatus,

                SelectedAuthors = bookToEdit.Authors.ToList(),
                SelectedGenres = bookToEdit.Genres.ToList()
            };

            viewModel.SelectedLanguage = viewModel.Languages
                .FirstOrDefault(l => l.Id == bookToEdit.LanguageId);

            viewModel.SelectedSeries = viewModel.Series
                .FirstOrDefault(s => s.Id == bookToEdit.SeriesId);

            var dialog = new BookDialog(viewModel, "Edit book")
            {
                Owner = Application.Current.MainWindow
            };

            if (dialog.ShowDialog() != true) return;

            if (viewModel.ISBN != null &&
                await context.Books.AnyAsync(b =>
                    b.ISBN == viewModel.ISBN && b.Id != book.Id))
            {
                MessageBox.Show(
                    "A book with this ISBN already exists.",
                    "Duplicate ISBN",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );
                return;
            }

            bookToEdit.Title = viewModel.Title;
            bookToEdit.ISBN = viewModel.ISBN;

            bookToEdit.PublishedYear = viewModel.PublishedYear != null
                ? int.Parse(viewModel.PublishedYear)
                : null;

            bookToEdit.Pages = viewModel.Pages != null
                ? int.Parse(viewModel.Pages)
                : null;

            bookToEdit.SeriesPart = viewModel.SeriesPart != null
                ? decimal.Parse(viewModel.SeriesPart)
                : null;

            bookToEdit.Rating = viewModel.Rating;
            bookToEdit.ReadingStatus = viewModel.ReadingStatus;

            bookToEdit.LanguageId = viewModel.SelectedLanguage!.Id;
            bookToEdit.SeriesId = viewModel.SelectedSeries?.Id;

            bookToEdit.Authors.Clear();

            foreach (var author in viewModel.SelectedAuthors)
            {
                bookToEdit.Authors.Add(author);
            }

            bookToEdit.Genres.Clear();

            foreach (var genre in viewModel.SelectedGenres)
            {
                bookToEdit.Genres.Add(genre);
            }

            await context.SaveChangesAsync();
            await LoadBooksAsync();
        }
        catch (DbUpdateException ex)
        {
            Debug.WriteLine(ex);
            MessageBox.Show(
                "Unable to save changes to the database. Please try again.",
                "Save failed",
                MessageBoxButton.OK,
                MessageBoxImage.Error
            );
        }
        catch (SqlException ex)
        {
            Debug.WriteLine(ex);
            MessageBox.Show(
                "A database error occurred. Please try again.",
                "Database error",
                MessageBoxButton.OK,
                MessageBoxImage.Error
            );
        }
    }

    [RelayCommand]
    private async Task DeleteBook(Book book)
    {
        var result = MessageBox.Show(
            $"Are you sure you want to delete {book.Title}?",
            "Delete book",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning
        );

        if (result != MessageBoxResult.Yes) return;

        try
        {
            await using var context = new ReadingTrackerContext();

            var bookToDelete = await context.Books.FindAsync(book.Id);

            if (bookToDelete == null)
            {
                MessageBox.Show(
                    "The selected book no longer exists.",
                    "Book not found",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );
                return;
            }

            context.Books.Remove(bookToDelete);

            await context.SaveChangesAsync();
            await LoadBooksAsync();
        }
        catch (DbUpdateException ex)
        {
            Debug.WriteLine(ex);
            MessageBox.Show(
                "Unable to save changes to the database. Please try again.",
                "Save failed",
                MessageBoxButton.OK,
                MessageBoxImage.Error
            );
        }
        catch (SqlException ex)
        {
            Debug.WriteLine(ex);
            MessageBox.Show(
                "A database error occurred. Please try again.",
                "Database error",
                MessageBoxButton.OK,
                MessageBoxImage.Error
            );
        }
    }

    [RelayCommand]
    private async Task ApplyFilters()
    {
        try
        {
            await LoadBooksAsync();
        }
        catch (SqlException ex)
        {
            Debug.WriteLine(ex);

            MessageBox.Show(
                "A database error occurred. Please try again.",
                "Database error",
                MessageBoxButton.OK,
                MessageBoxImage.Error
            );
        }
    }
}
