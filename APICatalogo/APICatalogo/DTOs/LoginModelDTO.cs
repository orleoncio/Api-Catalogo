using System.ComponentModel.DataAnnotations;

namespace APICatalogo.DTOs
{
    public class LoginModelDTO
    {
        [Required(ErrorMessage = "User name is required")]
        public string? UserName { get; set; }

        [Required(ErrorMessage = "Password is required")]
        public String? Password { get; set; }
    }
}
