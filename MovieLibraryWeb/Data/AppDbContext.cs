using Microsoft.EntityFrameworkCore;
using MovieLibraryWeb.Models;

namespace MovieLibraryWeb.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Movie> Movies { get; set; }
        public DbSet<Genre> Genres { get; set; }
        public DbSet<Director> Directors { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Вмикаємо проксі для Lazy Loading (потрібно для virtual властивостей)
            optionsBuilder.UseLazyLoadingProxies();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Робимо назву жанру унікальною
            modelBuilder.Entity<Genre>()
                .HasIndex(g => g.Name)
                .IsUnique();

            // Робимо ім'я режисера унікальним
            modelBuilder.Entity<Director>()
                .HasIndex(d => d.Name)
                .IsUnique();
        }
    }
}