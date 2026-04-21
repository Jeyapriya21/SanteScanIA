using Microsoft.EntityFrameworkCore;
using SanteScan.Api.Models;

namespace SanteScan.Api.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<User> Users { get; set; }
    public DbSet<Analysis> Analyses { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Relation : Un Utilisateur a plusieurs Analyses
        modelBuilder.Entity<Analysis>()
            .HasOne(a => a.User)
            .WithMany(u => u.Analyses)
            .HasForeignKey(a => a.UserId)
            .OnDelete(DeleteBehavior.SetNull); // Si on supprime l'user, on garde l'analyse (anonymisée)
    }
}