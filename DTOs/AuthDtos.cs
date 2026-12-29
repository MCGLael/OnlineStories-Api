
using System.ComponentModel.DataAnnotations;
namespace OnlineStories.API.DTOs { 
public class RegisterRequestDto
    {
    [Required(ErrorMessage = "Name can't be empty")]
    [MaxLength(120)]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email can't be empty")]
    [EmailAddress(ErrorMessage = "Email Invalid")]
    [MaxLength(120)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password can't be empty")]
    [MinLength(6, ErrorMessage = "Password need to be at least 6 characer")]
    public string Password { get; set; } = string.Empty;
}
    
    public class LoginRequestDto
{
    [Required(ErrorMessage = "Email can't be empty")]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password can't be empty")]
    public string Password { get; set; } = string.Empty;
}
    public class AuthRequestDto
{
    public string Token { get; set; } = string.Empty;
    public int UserId { get; set; }
    public string Email { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;
}

}