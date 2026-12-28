namespace ReadingTracker.Domain;

public class Author
{
    public int Id { get; set; }
    public string FirstName { get; set; }
    public string? LastName { get; set; }
    public DateOnly? BirthDate { get; set; }
    public DateOnly? DeathDate { get; set; }
    public ICollection<Book> Books { get; set; } = new List<Book>();
}
