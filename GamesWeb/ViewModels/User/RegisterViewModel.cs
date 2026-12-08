using System.ComponentModel.DataAnnotations;

namespace GamesWeb.ViewModels.User
{
    public class RegisterViewModel
    {
        [Required]
        [StringLength(100, MinimumLength = 2)]
        public string FirstName { get; set; }
            = string.Empty;

        [Required]
        [StringLength(100, MinimumLength = 2)]
        public string LastName { get; set; }
            = string.Empty;

        [Required]
        public string Username { get; set; }
            = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; }
            = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }
            = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        [Compare("Password",
            ErrorMessage = "Паролите не съвпадат.")]
        public string ConfirmPassword { get; set; }
            = string.Empty;
    }
}
