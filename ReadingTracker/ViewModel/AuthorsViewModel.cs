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

public partial class AuthorsViewModel : ObservableObject
{
    private bool _isLoaded;

    [ObservableProperty]
    private ObservableCollection<Author> _authors = [];
    public async Task LoadAuthorsAsync()
    {
        await using var context = new ReadingTrackerContext();
        var authors = await context.Authors
            .AsNoTracking()
            .OrderBy(a => a.LastName)
            .ThenBy(a => a.FirstName)
            .ToListAsync();

        Authors = new ObservableCollection<Author>(authors);
    }

    public async Task InitializeAsync()
    {
        if (!_isLoaded)
        {
            await LoadAuthorsAsync();
            _isLoaded = true;
        }
    }

    [RelayCommand]
    private async Task CreateAuthor()
    {
        var viewModel = new AuthorDialogViewModel();
        var dialog = new AuthorDialog(viewModel, "Add Author")
        {
            Owner = Application.Current.MainWindow
        };

        if (dialog.ShowDialog() == true)
        {
            try
            {
                await using var context = new ReadingTrackerContext();

                var newAuthor = new Author
                {
                    FirstName = viewModel.FirstName,
                    LastName = viewModel.LastName,
                    BirthDate = viewModel.BirthDate.HasValue
                        ? DateOnly.FromDateTime(viewModel.BirthDate.Value)
                        : null,
                    DeathDate = viewModel.DeathDate.HasValue
                        ? DateOnly.FromDateTime(viewModel.DeathDate.Value)
                        : null
                };

                context.Authors.Add(newAuthor);

                await context.SaveChangesAsync();
                await LoadAuthorsAsync();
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
    }

    [RelayCommand]
    private async Task EditAuthor(Author author)
    {
        var viewModel = new AuthorDialogViewModel
        {
            FirstName = author.FirstName,
            LastName = author.LastName,
            BirthDate = author.BirthDate?.ToDateTime(TimeOnly.MinValue),
            DeathDate = author.DeathDate?.ToDateTime(TimeOnly.MinValue)
        };
        var dialog = new AuthorDialog(viewModel, "Edit Author")
        {
            Owner = Application.Current.MainWindow
        };

        if (dialog.ShowDialog() == true)
        {
            try
            {
                await using var context = new ReadingTrackerContext();
                var authorToEdit = await context.Authors.FindAsync(author.Id);

                if (authorToEdit == null)
                {
                    MessageBox.Show(
                        "The selected Author no longer exists.",
                        "Author not found",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning
                    );
                    return;
                }

                authorToEdit.FirstName = viewModel.FirstName;
                authorToEdit.LastName = viewModel.LastName;
                authorToEdit.BirthDate = viewModel.BirthDate.HasValue
                    ? DateOnly.FromDateTime(viewModel.BirthDate.Value)
                    : null;
                authorToEdit.DeathDate = viewModel.DeathDate.HasValue
                    ? DateOnly.FromDateTime(viewModel.DeathDate.Value)
                    : null;

                await context.SaveChangesAsync();
                await LoadAuthorsAsync();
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
    }

    [RelayCommand]
    private async Task DeleteAuthor(Author author)
    {
        string fullName = author.LastName != null
            ? $"{author.FirstName} {author.LastName}"
            : author.FirstName;

        var result = MessageBox.Show(
            $"Are you sure you want to delete {fullName}?",
            "Delete Series",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning
        );

        if (result != MessageBoxResult.Yes) return;

        try
        {
            await using var context = new ReadingTrackerContext();
            var authorToDelete = await context.Authors.FindAsync(author.Id);

            if (authorToDelete == null)
            {
                MessageBox.Show(
                    "The selected Author no longer exists.",
                    "Author not found",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );
                return;
            }

            if (await context.Books.AnyAsync(b => b.Authors.Any(a => a.Id == author.Id)))
            {
                MessageBox.Show(
                    "Cannot delete an author that is associated with one or more books.",
                    "Author in use",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );
                return;
            }

            context.Authors.Remove(authorToDelete);

            await context.SaveChangesAsync();
            await LoadAuthorsAsync();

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
}
