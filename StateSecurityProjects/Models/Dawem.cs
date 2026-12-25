using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace StateSecurityProjects.Models;

[Table("dawem")]
public class Dawem
{
    [Key, Column("serial")]
    public int Serial { get; set; }

    [Required, Column("DayDate"), Display(Name = "Day Date")]
    public DateOnly DayDate { get; set; } = DateOnly.FromDateTime(DateTime.Now);

    [Required, Column("Department"), StringLength(100), Display(Name = "Department")]
    public string Department { get; set; } = string.Empty;

    [Required, Column("FirstName"), StringLength(40), Display(Name = "First Name")]
    public string FirstName { get; set; } = string.Empty;

    [Required, Column("LastName"), StringLength(40), Display(Name = "Last Name")]
    public string LastName { get; set; } = string.Empty;

    [Required, Range(1, int.MaxValue), Column("Code"), Display(Name = "Code")]
    public int Code { get; set; }

    [Required, Column("Retba"), Display(Name = "Retba")]
    public byte Retba { get; set; }

    [Required, Range(0, 1), Column("status"), Display(Name = "Status")]
    public sbyte Status { get; set; } = 0;

    [Column("uuser"), StringLength(50)]
    public string? UUser { get; set; }

    [Column("udate")]
    public DateOnly? UDate { get; set; }

    [Column("muser"), StringLength(50)]
    public string? MUser { get; set; }

    [Column("mdate")]
    public DateOnly? MDate { get; set; }

    [ForeignKey("Retba")]
    public DawemRanks? DawemRank { get; set; }
}
