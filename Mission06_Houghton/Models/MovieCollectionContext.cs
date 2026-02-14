using Microsoft.EntityFrameworkCore;

namespace Mission06_Houghton.Models
{
    public class MovieCollectionContext : DbContext
    {
        public MovieCollectionContext(DbContextOptions<MovieCollectionContext> options) : base(options) 
        { 
        }

        public DbSet<Movie> Movies { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Movie>().HasData(
                new Movie { MovieId = 1, Category = "Action/Sci-Fi", Title = "The Matrix", Year = 1999, Director = "The Wachowskis", Rating = "R", Edited = false, LentTo = "", Notes = "Best movie ever." },
                new Movie { MovieId = 2, Category = "Drama", Title = "The Prestige", Year = 2006, Director = "Christopher Nolan", Rating = "PG-13", Edited = false, LentTo = "Joel", Notes = "Mind blowing twist." },
                new Movie { MovieId = 3, Category = "Comedy", Title = "Napoleon Dynamite", Year = 2004, Director = "Jared Hess", Rating = "PG", Edited = false, LentTo = "", Notes = "Gosh!" }
            );
        }
    }
}