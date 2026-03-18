using Microsoft.EntityFrameworkCore;
using PlaceIO.Server.Models;

namespace PlaceIO.Server;

public class AppDbContext  : DbContext
{
    public DbSet<Pixel> Pixels { get; set; }
    public DbSet<User> Users { get; set; }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=db.db");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Pixel>().HasOne(o => o.Owner).WithMany(o => o.PixelsOwned).HasForeignKey(o => o.OwnerId);
    }
    
}