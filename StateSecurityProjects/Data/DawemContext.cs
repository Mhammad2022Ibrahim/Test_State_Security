using Microsoft.EntityFrameworkCore;
using StateSecurityProjects.Models;

namespace StateSecurityProjects.Data;
public class DawemContext : DbContext
{
    public DawemContext(DbContextOptions<DawemContext> options) : base(options) { }
    public DbSet<Dawem> Dawems { get; set; }
    public DbSet<DawemRanks> DawemRanks { get; set; }
    public DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Dawem>().ToTable("dawem");
        modelBuilder.Entity<DawemRanks>().ToTable("dawemranks");
    }
}