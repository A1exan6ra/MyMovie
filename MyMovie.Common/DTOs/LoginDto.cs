using System.ComponentModel.DataAnnotations;

namespace MyMovie.Common.DTOs
{
    /// <summary>
    /// DTO для входа в систему
    /// </summary>
    public class LoginDto
    {
        [Required(ErrorMessage = "Email обязателен")]
        [EmailAddress(ErrorMessage = "Некорректный email")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Пароль обязателен")]
        [MinLength(6, ErrorMessage = "Пароль должен быть не менее 6 символов")]
        public string Password { get; set; } = string.Empty;

        public bool RememberMe { get; set; }
    }
}
