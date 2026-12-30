using ReadingTracker.Domain;
using ReadingTracker.Infrastructure.Model;

namespace ReadingTracker.Infrastructure.Seeding;

public static class DatabaseSeeder
{
    public static void SeedLanguages(ReadingTrackerContext context)
    {
        var languages = new List<string>
        {
            "Swedish",
            "English",
            "German"
        };

        foreach (var language in languages)
        {
            if (!context.Languages.Any(l => l.Name == language))
            {
                var newLanguage = new Language
                {
                    Name = language
                };

                context.Languages.Add(newLanguage);
            }

        }

        context.SaveChanges();
    }

    public static void SeedGenres(ReadingTrackerContext context)
    {
        var genres = new List<string>
        {
            "Epic Fantasy",
            "Fantasy",
            "Post-apocalyptic Fiction"
        };

        foreach (var genre in genres)
        {
            if (!context.Genres.Any(g => g.Name == genre))
            {
                var newGenre = new Genre
                {
                    Name = genre
                };

                context.Genres.Add(newGenre);
            }
        }

        context.SaveChanges();
    }

    public static void SeedAuthors(ReadingTrackerContext context)
    {
        var authors = new List<Author>
        {
            new()
            {
                FirstName = "Brandon",
                LastName = "Sanderson",
                BirthDate = new DateOnly(1975, 12, 19),
            },
            new()
            {
                FirstName = "Robert",
                LastName = "Jordan",
                BirthDate = new DateOnly(1948, 10, 17),
                DeathDate = new DateOnly(2007, 09, 16)
            },
            new()
            {
                FirstName = "Kyle",
                LastName = "West",
                BirthDate = new DateOnly(1988, 02, 12),
            }
        };

        foreach (var author in authors)
        {
            if (!context.Authors.Any(a => a.FirstName == author.FirstName && a.LastName == author.LastName))
            {
                context.Authors.Add(author);
            }
        }

        context.SaveChanges();
    }

    public static void SeedSeries(ReadingTrackerContext context)
    {
        var seriesNames = new List<string>
        {
            "The Stormlight Archive",
            "The Wheel of Time",
            "The Wasteland Chronicles"
        };

        foreach (var seriesName in seriesNames)
        {
            if (!context.Series.Any(g => g.Name == seriesName))
            {
                var newSeries = new Series
                {
                    Name = seriesName
                };

                context.Series.Add(newSeries);
            }
        }

        context.SaveChanges();
    }

    public static void SeedBooks(ReadingTrackerContext context)
    {
        var brandonSanderson = context.Authors.Single(a => a.FirstName == "Brandon" && a.LastName == "Sanderson");
        var robertJordan = context.Authors.Single(a => a.FirstName == "Robert" && a.LastName == "Jordan");

        var epicFantasy = context.Genres.Single(g => g.Name == "Epic Fantasy");
        var fantasy = context.Genres.Single(g => g.Name == "Fantasy");

        var english = context.Languages.Single(l => l.Name == "English");

        var theStormlightArchive = context.Series.Single(s => s.Name == "The Stormlight Archive");
        var theWheelOfTime = context.Series.Single(s => s.Name == "The Wheel of Time");

        var books = new List<Book>
        {
            new()
            {
                Title = "The Way of Kings",
                ISBN = "9781429992800",
                LanguageId = english.Id,
                Pages = 1124,
                SeriesId = theStormlightArchive.Id,
                SeriesPart = 1,
                PublishedYear = 2010,
                ReadingStatus = ReadingStatus.Read,
                Rating = 4,
                Authors = [brandonSanderson],
                Genres = [epicFantasy]
            },
            new()
            {
                Title = "The Gathering Storm",
                LanguageId = english.Id,
                Pages = 846,
                SeriesId = theWheelOfTime.Id,
                SeriesPart = 12,
                PublishedYear = 2009,
                ReadingStatus = ReadingStatus.Read,
                Rating = 4,
                Authors = [robertJordan, brandonSanderson],
                Genres = [epicFantasy]
            },
            new()
            {
                Title = "Elantris",
                LanguageId = english.Id,
                Pages = 616,
                PublishedYear = 2005,
                ReadingStatus = ReadingStatus.Read,
                Rating = 3,
                Authors = [brandonSanderson],
                Genres = [fantasy]
            }
        };

        foreach (var book in books)
        {
            var authorIds = book.Authors.Select(a => a.Id).ToList();

            if (!context.Books.Any(b =>
                book.ISBN != null
                    ? b.ISBN == book.ISBN
                    : b.Title == book.Title &&
                        b.LanguageId == book.LanguageId &&
                        b.Authors.Count == authorIds.Count &&
                        b.Authors.All(a => authorIds.Contains(a.Id))
                )
            )
            {
                context.Books.Add(book);
            }
        }

        context.SaveChanges();
    }
}