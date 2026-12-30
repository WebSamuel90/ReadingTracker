using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using ReadingTracker.Domain;
using ReadingTracker.Infrastructure.Model;
using ReadingTracker.Presentation.Dialogs;
using System.Collections.ObjectModel;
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
        var viewModel = new LanguageDialogViewModel();
        var dialog = new LanguageDialog(viewModel, "Add language")
        {
            Owner = Application.Current.MainWindow
        };

        if (dialog.ShowDialog() == true)
        {
            await using var context = new ReadingTrackerContext();

            var name = viewModel.Name;

            if (await context.Languages.AnyAsync(l => l.Name == name))
            {
                MessageBox.Show("The language already exists");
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
    }

    [RelayCommand]
    private async Task EditLanguage(Language language)
    {
        var viewModel = new LanguageDialogViewModel()
        {
            Name = language.Name
        };

        var dialog = new LanguageDialog(viewModel, "Edit language")
        {
            Owner = Application.Current.MainWindow
        };

        if (dialog.ShowDialog() == true)
        {
            await using var context = new ReadingTrackerContext();
            var languageToEdit = await context.Languages.FindAsync(language.Id);

            if (languageToEdit == null)
            {
                MessageBox.Show("The language doesn't exist");
                return;
            }

            if (await context.Languages.AnyAsync(l => l.Name == viewModel.Name && l.Id != language.Id))
            {
                MessageBox.Show("The language already exist");
                return;
            }

            languageToEdit.Name = viewModel.Name;

            await context.SaveChangesAsync();
            await LoadLanguagesAsync();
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

        await using var context = new ReadingTrackerContext();
        var languageToDelete = await context.Languages.FindAsync(language.Id);

        if (languageToDelete == null)
        {
            MessageBox.Show("The language doesn't exist");
            return;
        }

        if (await context.Books.AnyAsync(b => b.LanguageId == language.Id))
        {
            MessageBox.Show("Cannot delete a language that is used by one or more books.");
            return;
        }

        context.Languages.Remove(languageToDelete);

        await context.SaveChangesAsync();
        await LoadLanguagesAsync();
    }
}
