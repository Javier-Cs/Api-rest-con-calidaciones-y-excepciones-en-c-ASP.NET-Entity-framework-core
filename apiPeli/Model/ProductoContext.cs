using Microsoft.EntityFrameworkCore;

namespace apiPeli.Model
{
    public class ProductoContext : DbContext
    {
        public ProductoContext(DbContextOptions options) : base(options)
        {
        }

        protected ProductoContext()
        {
        }

        public DbSet<Movie> Peliculas_tbl { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("movie");
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Movie>().HasIndex(c => c.Id).IsUnique();
        }
    }
}
