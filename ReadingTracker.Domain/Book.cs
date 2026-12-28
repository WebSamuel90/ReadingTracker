namespace ReadingTracker.Domain;

public enum ReadingStatus
{
    WantToRead,
    Reading,
    Read,
    DidNotFinish
}

public class Book
{
    public int Id { get; set; }
    public string? ISBN { get; set; }
    public string Title { get; set; }
    public int LanguageId { get; set; }
    public int? PublishedYear { get; set; }
    public int? SeriesId { get; set; }
    public decimal? SeriesPart { get; set; }
    public int? Pages { get; set; }
    public int? Rating { get; set; }
    public ReadingStatus ReadingStatus { get; set; }
    public Language Language { get; set; }
    public Series? Series { get; set; }
    public ICollection<Author> Authors { get; set; } = new List<Author>();
    public ICollection<Genre> Genres { get; set; } = new List<Genre>();
}
