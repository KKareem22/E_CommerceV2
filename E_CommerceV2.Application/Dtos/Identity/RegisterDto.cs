using System.ComponentModel.DataAnnotations;

namespace E_CommerceV2.Application.Dtos.Identity
{
    public class RegisterDto
    {
        [Required(ErrorMessage = "Email is required"), EmailAddress]
        public string Email { get; set; } = default!;
        [Required(ErrorMessage = "Password is required")]
        public string Password { get; set; } = default!;
        [Required(ErrorMessage = "User Name is required")]
        public string UserName { get; set; } = default!;
        [Required(ErrorMessage = "Display Name is required")]
        public string DisplayName { get; set; } = default!;
        public string? PhoneNumber { get; set; }
    }
}
