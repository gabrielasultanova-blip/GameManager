using System.ComponentModel.DataAnnotations;

namespace GamesWeb.ViewModels.User
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Въведете потребителското име.")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Въведете парола.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        public bool RememberMe { get; set; }
    }
}
