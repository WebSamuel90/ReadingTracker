using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Data.SqlClient;
using System.Diagnostics;
using System.Windows;

namespace ReadingTracker.Presentation.ViewModel;

public partial class MainWindowViewModel : ObservableObject
{
    [ObservableProperty]
    private ObservableObject? _currentViewModel;

    public LanguagesViewModel LanguagesViewModel { get; }
    public GenresViewModel GenresViewModel { get; }
    public SeriesViewModel SeriesViewModel { get; }
    public AuthorsViewModel AuthorsViewModel { get; }
    public BooksViewModel BooksViewModel { get; }

    public MainWindowViewModel()
    {
        LanguagesViewModel = new LanguagesViewModel();
        GenresViewModel = new GenresViewModel();
        SeriesViewModel = new SeriesViewModel();
        AuthorsViewModel = new AuthorsViewModel();
        BooksViewModel = new BooksViewModel();
    }

    [RelayCommand]
    private async Task NavigateToLanguages()
    {
        try
        {
            await LanguagesViewModel.InitializeAsync();
            CurrentViewModel = LanguagesViewModel;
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
    private async Task NavigateToGenres()
    {
        try
        {
            await GenresViewModel.InitializeAsync();
            CurrentViewModel = GenresViewModel;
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
    private async Task NavigateToSeries()
    {
        try
        {
            await SeriesViewModel.InitializeAsync();
            CurrentViewModel = SeriesViewModel;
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
    private async Task NavigateToAuthors()
    {
        try
        {
            await AuthorsViewModel.InitializeAsync();
            CurrentViewModel = AuthorsViewModel;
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
    private async Task NavigateToBooks()
    {
        try
        {
            await BooksViewModel.InitializeAsync();
            CurrentViewModel = BooksViewModel;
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
