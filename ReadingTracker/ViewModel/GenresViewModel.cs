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

public partial class GenresViewModel : ObservableObject
{
    private bool _isLoaded;

    [ObservableProperty]
    private ObservableCollection<Genre> _genres = [];
    public async Task LoadGenresAsync()
    {
        await using var context = new ReadingTrackerContext();
        var genres = await context.Genres
            .AsNoTracking()
            .OrderBy(g => g.Name)
            .ToListAsync();

        Genres = new ObservableCollection<Genre>(genres);
    }

    public async Task InitializeAsync()
    {
        if (!_isLoaded)
        {
            await LoadGenresAsync();
            _isLoaded = true;
        }
    }

    [RelayCommand]
    private async Task CreateGenre()
    {
        var viewModel = new NameDialogViewModel(100);
        var dialog = new NameDialog(viewModel, "Add genre")
        {
            Owner = Application.Current.MainWindow
        };

        if (dialog.ShowDialog() == true)
        {
            try
            {
                await using var context = new ReadingTrackerContext();

                var name = viewModel.Name;

                if (await context.Genres.AnyAsync(g => g.Name == name))
                {
                    MessageBox.Show(
                        "The genre already exists",
                        "Duplicate genre",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning
                    );
                    return;
                }

                var newGenre = new Genre
                {
                    Name = name
                };

                context.Genres.Add(newGenre);

                await context.SaveChangesAsync();
                await LoadGenresAsync();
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
    private async Task EditGenre(Genre genre)
    {
        var viewModel = new NameDialogViewModel(100)
        {
            Name = genre.Name
        };

        var dialog = new NameDialog(viewModel, "Edit genre")
        {
            Owner = Application.Current.MainWindow
        };

        if (dialog.ShowDialog() == true)
        {
            try
            {
                await using var context = new ReadingTrackerContext();
                var genreToEdit = await context.Genres.FindAsync(genre.Id);

                if (genreToEdit == null)
                {
                    MessageBox.Show(
                        "The selected genre no longer exists.",
                        "Genre not found",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning
                    );
                    return;
                }

                if (await context.Genres.AnyAsync(g => g.Name == viewModel.Name && g.Id != genre.Id))
                {
                    MessageBox.Show(
                         "The genre already exists",
                         "Duplicate genre",
                         MessageBoxButton.OK,
                         MessageBoxImage.Warning
                     );
                    return;
                }

                genreToEdit.Name = viewModel.Name;

                await context.SaveChangesAsync();
                await LoadGenresAsync();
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
    private async Task DeleteGenre(Genre genre)
    {

        var result = MessageBox.Show(
            $"Are you sure you want to delete {genre.Name}?",
            "Delete genre",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning
        );

        if (result != MessageBoxResult.Yes) return;

        try
        {
            await using var context = new ReadingTrackerContext();
            var genreToDelete = await context.Genres.FindAsync(genre.Id);

            if (genreToDelete == null)
            {
                MessageBox.Show(
                    "The selected genre no longer exists.",
                    "Genre not found",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );
                return;
            }

            context.Genres.Remove(genreToDelete);

            await context.SaveChangesAsync();
            await LoadGenresAsync();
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
