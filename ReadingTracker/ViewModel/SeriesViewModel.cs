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

public partial class SeriesViewModel : ObservableObject
{
    private bool _isLoaded;

    [ObservableProperty]
    private ObservableCollection<Series> _series = [];
    public async Task LoadSeriesAsync()
    {
        await using var context = new ReadingTrackerContext();
        var series = await context.Series
            .AsNoTracking()
            .OrderBy(s => s.Name)
            .ToListAsync();

        Series = new ObservableCollection<Series>(series);
    }

    public async Task InitializeAsync()
    {
        if (!_isLoaded)
        {
            await LoadSeriesAsync();
            _isLoaded = true;
        }
    }

    [RelayCommand]
    private async Task CreateSeries()
    {
        var viewModel = new NameDialogViewModel(200);
        var dialog = new NameDialog(viewModel, "Add Series")
        {
            Owner = Application.Current.MainWindow
        };

        if (dialog.ShowDialog() == true)
        {
            try
            {
                await using var context = new ReadingTrackerContext();

                var name = viewModel.Name;

                var newSeries = new Series
                {
                    Name = name
                };

                context.Series.Add(newSeries);

                await context.SaveChangesAsync();
                await LoadSeriesAsync();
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
    private async Task EditSeries(Series series)
    {
        var viewModel = new NameDialogViewModel(200)
        {
            Name = series.Name
        };

        var dialog = new NameDialog(viewModel, "Edit Series")
        {
            Owner = Application.Current.MainWindow
        };

        if (dialog.ShowDialog() == true)
        {
            try
            {
                await using var context = new ReadingTrackerContext();
                var seriesToEdit = await context.Series.FindAsync(series.Id);

                if (seriesToEdit == null)
                {
                    MessageBox.Show(
                        "The selected Series no longer exists.",
                        "Series not found",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning
                    );
                    return;
                }

                seriesToEdit.Name = viewModel.Name;

                await context.SaveChangesAsync();
                await LoadSeriesAsync();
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
    private async Task DeleteSeries(Series series)
    {

        var result = MessageBox.Show(
            $"Are you sure you want to delete {series.Name}?",
            "Delete Series",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning
        );

        if (result != MessageBoxResult.Yes) return;

        try
        {
            await using var context = new ReadingTrackerContext();
            var seriesToDelete = await context.Series.FindAsync(series.Id);

            if (seriesToDelete == null)
            {
                MessageBox.Show(
                    "The selected Series no longer exists.",
                    "Series not found",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );
                return;
            }

            if (await context.Books.AnyAsync(b => b.SeriesId == series.Id))
            {
                MessageBox.Show(
                    "Cannot delete a Series that is used by one or more books.",
                    "Series in use",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );
                return;
            }

            context.Series.Remove(seriesToDelete);

            await context.SaveChangesAsync();
            await LoadSeriesAsync();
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
