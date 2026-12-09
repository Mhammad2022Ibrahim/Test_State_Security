using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace StateSecurityProjects.Models;

[Table("dawemranks")]
public class DawemRanks
{
    [Key, Column("RankId")]
    public byte RankId { get; set; }

    [Required, Column("RankName"), StringLength(30)]
    public string RankName { get; set; } = string.Empty;

    public ICollection<Dawem> Dawems { get; set; } = [];
}
