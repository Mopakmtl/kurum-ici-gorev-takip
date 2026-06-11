using Microsoft.EntityFrameworkCore;
using KurumIciGorev.Models;

namespace KurumIciGorev.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Departman> Departmanlar { get; set; }
        public DbSet<Personel> Personeller { get; set; }
        public DbSet<Gorev> Gorevler { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Personel>()
                .HasIndex(e => e.Email).IsUnique();

            modelBuilder.Entity<Personel>()
                .HasOne(p => p.Departman)
                .WithMany(d => d.Personeller)
                .HasForeignKey(p => p.DepartmanId);

            modelBuilder.Entity<Gorev>()
                .HasOne(g => g.AtayanPersonel)
                .WithMany(p => p.AtayanGorevler)
                .HasForeignKey(g => g.AtayanPersonelId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Gorev>()
                .HasOne(g => g.AtananPersonel)
                .WithMany(p => p.AtananGorevler)
                .HasForeignKey(g => g.AtananPersonelId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
