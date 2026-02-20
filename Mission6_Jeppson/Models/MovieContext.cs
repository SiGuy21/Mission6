using Microsoft.EntityFrameworkCore;

namespace Mission6_Jeppson.Models
{
    /// <summary>
    /// Database context for Joel Hilton Movie Collection.
    /// Uses the JoelHiltonMovieCollection.sqlite database.
    /// </summary>
    public class MovieContext : DbContext
    {
        public MovieContext(DbContextOptions<MovieContext> options) : base(options)
        {
        }

        public DbSet<Movie> Movies { get; set; }
        public DbSet<Category> Categories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Movie entity - match existing database schema
            modelBuilder.Entity<Movie>()
                .ToTable("Movies")
                .HasOne(m => m.Category)
                .WithMany(c => c.Movies)
                .HasForeignKey(m => m.CategoryId)
                .OnDelete(DeleteBehavior.SetNull);

            // Configure Category entity
            modelBuilder.Entity<Category>()
                .ToTable("Categories");
        }
    }
}
