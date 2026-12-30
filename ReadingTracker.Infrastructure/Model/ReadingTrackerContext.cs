using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using ReadingTracker.Domain;
using ReadingTracker.Infrastructure.Seeding;

namespace ReadingTracker.Infrastructure.Model;

public class ReadingTrackerContext : DbContext
{
    public DbSet<Book> Books { get; set; }
    public DbSet<Author> Authors { get; set; }
    public DbSet<Genre> Genres { get; set; }
    public DbSet<Language> Languages { get; set; }
    public DbSet<Series> Series { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        var config = new ConfigurationBuilder()
             .AddUserSecrets<ReadingTrackerContext>()
             .Build();

        var connectionString = new SqlConnectionStringBuilder()
        {
            DataSource = config["Server"],
            InitialCatalog = config["Database"],
            IntegratedSecurity = true,
            TrustServerCertificate = true
        }.ToString();

        optionsBuilder.UseSqlServer(connectionString)
            .UseSeeding((context, _) =>
            {
                DatabaseSeeder.SeedLanguages((ReadingTrackerContext)context);
                DatabaseSeeder.SeedGenres((ReadingTrackerContext)context);
                DatabaseSeeder.SeedAuthors((ReadingTrackerContext)context);
                DatabaseSeeder.SeedSeries((ReadingTrackerContext)context);
                DatabaseSeeder.SeedBooks((ReadingTrackerContext)context);
            });
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.UseCollation("Finnish_Swedish_CI_AS");

        modelBuilder.Entity<Book>(entity =>
        {
            entity.HasIndex(e => e.ISBN)
                .IsUnique();

            entity.Property(e => e.Title)
                .HasMaxLength(300)
                .IsRequired();
            entity.Property(e => e.ISBN)
                .HasMaxLength(13);
            entity.Property(e => e.SeriesPart)
                .HasPrecision(6, 2);
            entity.HasOne(e => e.Language)
                .WithMany(e => e.Books)
                .HasForeignKey(e => e.LanguageId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Series)
                .WithMany(e => e.Books)
                .HasForeignKey(e => e.SeriesId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasMany(e => e.Authors)
                .WithMany(e => e.Books);
            entity.HasMany(e => e.Genres)
                .WithMany(e => e.Books);
        });

        modelBuilder.Entity<Author>(entity =>
        {
            entity.Property(e => e.FirstName)
                .HasMaxLength(100)
                .IsRequired();
            entity.Property(e => e.LastName)
                .HasMaxLength(100);
        });

        modelBuilder.Entity<Genre>(entity =>
        {
            entity.HasIndex(e => e.Name)
                .IsUnique();

            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .IsRequired();
        });

        modelBuilder.Entity<Language>(entity =>
        {
            entity.HasIndex(e => e.Name)
                .IsUnique();

            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .IsRequired();
        });

        modelBuilder.Entity<Series>(entity =>
        {
            entity.Property(e => e.Name)
                .HasMaxLength(200)
                .IsRequired();
        });
    }
}
