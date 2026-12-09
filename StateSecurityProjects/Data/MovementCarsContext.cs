using Microsoft.EntityFrameworkCore;
using StateSecurityProjects.Models;

namespace StateSecurityProjects.Data;

public class MovementCarsContext : DbContext
{
    public MovementCarsContext(DbContextOptions<MovementCarsContext> options) : base(options) { }

    public DbSet<CarMovement> CarMovements { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CarMovement>().ToTable("movement_cars");
    }
}
