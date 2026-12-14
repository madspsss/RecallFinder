using Microsoft.EntityFrameworkCore;
using RecallFinder.Models;

namespace RecallFinder.Data;

// Connects the models to the SQLite database
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Notice> Notices => Set<Notice>();
    public DbSet<Finding> Findings => Set<Finding>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // One notice can have many findings; deleting a notice removes its findings
        modelBuilder.Entity<Finding>()
            .HasOne(f => f.Notice)
            .WithMany(n => n.Findings)
            .HasForeignKey(f => f.NoticeId)
            .OnDelete(DeleteBehavior.Cascade);

        // Indexes for the columns used to filter searches
        modelBuilder.Entity<Notice>().HasIndex(n => n.RecallNumber);
        modelBuilder.Entity<Notice>().HasIndex(n => n.ProductCode);
        modelBuilder.Entity<Finding>().HasIndex(f => f.ReviewName);
    }
}
