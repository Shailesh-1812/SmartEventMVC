using System.ComponentModel.DataAnnotations;

namespace SmartEventMVC.Models
{
    public class User
    {
        public int UserId { get; set; }   // ✅ match API

        public string Name { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Role { get; set; } = string.Empty;
    }

    // ✅ REGISTER DTO
    public class RegisterDTO
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;

        [Required]
        [Compare("Password")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }

    // ✅ LOGIN DTO (IMPORTANT FIX)
    public class LoginDTO
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;   // ✅ FIXED

        [Required]
        public string Password { get; set; } = string.Empty;
    }
}