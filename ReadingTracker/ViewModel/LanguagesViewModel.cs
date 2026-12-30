using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.EntityFrameworkCore;
using ReadingTracker.Domain;
using ReadingTracker.Infrastructure.Model;
using System.Collections.ObjectModel;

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
}
