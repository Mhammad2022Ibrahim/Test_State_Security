using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StateSecurityProjects.Models;

[Table("movement_cars")]
public class CarMovement
{
    [Key, Column("serial")]
    public int Serial { get; set; }

    [Required, Column("entrancedate"), Display(Name = "Entry Date")]
    public DateOnly EntranceDate { get; set; } = DateOnly.FromDateTime(DateTime.Now);

    [Required, Column("entrancetime"), Display(Name = "Entry Time")]
    public TimeOnly EntranceTime { get; set; } = TimeOnly.FromDateTime(DateTime.Now);

    [Required, Column("number_car"), StringLength(20), Display(Name = "Car Number")]
    [RegularExpression(@"^[A-Z][0-9]{6}$", ErrorMessage = "Car Number must start with a capital letter followed by 6 digits (e.g. B234789)")]
    public string NumberCar { get; set; } = "";

    [Column("type_car"), StringLength(20), Display(Name = "Car Type")]
    public string? TypeCar { get; set; }

    [Column("color_car"), StringLength(20), Display(Name = "Car Color")]
    public string? ColorCar { get; set; }

    [Column("dark_window"), Display(Name = "Dark Window")]
    public bool DarkWindow { get; set; } = false;

    [Column("driver_fullname"), StringLength(100), Display(Name = "Driver Full Name")]
    public string? DriverFullName { get; set; }

    [Column("exitdate"), Display(Name = "Exit Date")]
    public DateOnly? ExitDate { get; set; }

    [Column("exittime"), Display(Name = "Exit Time")]
    public TimeOnly? ExitTime { get; set; }

    [Column("uuser"), StringLength(10)]
    public string? UUser { get; set; }

    [Column("udate")]
    public DateOnly? UDate { get; set; }

    [Column("muser"), StringLength(10)]
    public string? MUser { get; set; }

    [Column("mdate")]
    public DateOnly? MDate { get; set; }
}
