using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StateSecurityProjects.Models;

[Table("users")]
public class User
{
    [Key, Column("Id")]
    public int Id { get; set; }

    [Required, Column("Username"), StringLength(50)]
    public string Username { get; set; } = string.Empty;

    [Required, Column("PasswordHash"), StringLength(255)]
    public string PasswordHash { get; set; } = string.Empty;

    [Required, Column("Role"), StringLength(20)]
    public string Role { get; set; } = "user";

    [Column("CreatedAt")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
