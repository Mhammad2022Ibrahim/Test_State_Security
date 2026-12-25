using System.ComponentModel.DataAnnotations;

namespace StateSecurityProjects.Models;

public class RegisterViewModel
{
    [Required, StringLength(10, MinimumLength = 3), RegularExpression(@"^[A-Za-z0-9._-]+$"), Display(Name = "Username")]
    public string Username { get; set; } = string.Empty;

    [Required, StringLength(100, MinimumLength = 6), DataType(DataType.Password), Display(Name = "Password")]
    public string Password { get; set; } = string.Empty;

    [Required, DataType(DataType.Password), Compare("Password"), Display(Name = "Confirm Password")]
    public string ConfirmPassword { get; set; } = string.Empty;
}

public class LoginViewModel
{
    [Required, StringLength(50), Display(Name = "Username")]
    public string Username { get; set; } = string.Empty;

    [Required, DataType(DataType.Password), Display(Name = "Password")]
    public string Password { get; set; } = string.Empty;
}
