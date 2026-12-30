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

public partial class LanguagesViewModel : ObservableObject
{
    private bool _isLoaded;

    [ObservableProperty]
    private ObservableCollection<Language> _languages = [];
    public async Task LoadLanguagesAsync()
    {
        await using var context = new ReadingTrackerContext();
        var languages = await context.Languages
            .AsNoTracking()
            .OrderBy(l => l.Name)
            .ToListAsync();

        Languages = new ObservableCollection<Language>(languages);
    }

    public async Task InitializeAsync()
    {
        if (!_isLoaded)
        {
            await LoadLanguagesAsync();
            _isLoaded = true;
        }
    }

    [RelayCommand]
    private async Task CreateLanguage()
    {
        var viewModel = new NameDialogViewModel(50);
        var dialog = new NameDialog(viewModel, "Add language")
        {
            Owner = Application.Current.MainWindow
        };

        if (dialog.ShowDialog() == true)
        {
            try
            {
                await using var context = new ReadingTrackerContext();

                var name = viewModel.Name;

                if (await context.Languages.AnyAsync(l => l.Name == name))
                {
                    MessageBox.Show(
                        "The language already exists",
                        "Duplicate language",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning
                    );
                    return;
                }

                var newLanguage = new Language
                {
                    Name = name
                };

                context.Languages.Add(newLanguage);

                await context.SaveChangesAsync();
                await LoadLanguagesAsync();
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
    private async Task EditLanguage(Language language)
    {
        var viewModel = new NameDialogViewModel(50)
        {
            Name = language.Name
        };

        var dialog = new NameDialog(viewModel, "Edit language")
        {
            Owner = Application.Current.MainWindow
        };

        if (dialog.ShowDialog() == true)
        {
            try
            {
                await using var context = new ReadingTrackerContext();
                var languageToEdit = await context.Languages.FindAsync(language.Id);

                if (languageToEdit == null)
                {
                    MessageBox.Show(
                        "The selected language no longer exists.",
                        "Language not found",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning
                    );
                    return;
                }

                if (await context.Languages.AnyAsync(l => l.Name == viewModel.Name && l.Id != language.Id))
                {
                    MessageBox.Show(
                         "The language already exists",
                         "Duplicate language",
                         MessageBoxButton.OK,
                         MessageBoxImage.Warning
                     );
                    return;
                }

                languageToEdit.Name = viewModel.Name;

                await context.SaveChangesAsync();
                await LoadLanguagesAsync();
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
    private async Task DeleteLanguage(Language language)
    {

        var result = MessageBox.Show(
            $"Are you sure you want to delete {language.Name}?",
            "Delete language",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning
        );

        if (result != MessageBoxResult.Yes) return;

        try
        {
            await using var context = new ReadingTrackerContext();
            var languageToDelete = await context.Languages.FindAsync(language.Id);

            if (languageToDelete == null)
            {
                MessageBox.Show(
                    "The selected language no longer exists.",
                    "Language not found",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );
                return;
            }

            if (await context.Books.AnyAsync(b => b.LanguageId == language.Id))
            {
                MessageBox.Show(
                    "Cannot delete a language that is used by one or more books.",
                    "Language in use",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );
                return;
            }

            context.Languages.Remove(languageToDelete);

            await context.SaveChangesAsync();
            await LoadLanguagesAsync();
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
