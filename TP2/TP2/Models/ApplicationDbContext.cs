using Microsoft.EntityFrameworkCore;

namespace TP2.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Movie>? Movies { get; set; }
        public DbSet<Genre> Genres { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Customer>().
                HasMany(c => c.LikedMovies).
                WithMany()
               .UsingEntity(j => j.ToTable("CustomerLikedMovies"));

        }
    }
}
