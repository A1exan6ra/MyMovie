using System.Threading.Tasks;
using MyMovie.Common.DTOs;

namespace MyMovie.Common.Interfaces
{
    /// <summary>
    /// Интерфейс сервиса аутентификации
    /// </summary>
    public interface IAuthenticationService
    {
        /// <summary>
        /// Вход пользователя
        /// </summary>
        Task<AuthResultDto> LoginAsync(LoginDto loginDto);

        /// <summary>
        /// Регистрация нового пользователя
        /// </summary>
        Task<AuthResultDto> RegisterAsync(RegisterDto registerDto);

        /// <summary>
        /// Выход пользователя
        /// </summary>
        Task<bool> LogoutAsync(int userId);

        /// <summary>
        /// Смена пароля
        /// </summary>
        Task<bool> ChangePasswordAsync(int userId, ChangePasswordDto changePasswordDto);

        /// <summary>
        /// Восстановление пароля (запрос)
        /// </summary>
        Task<bool> ForgotPasswordAsync(string email);

        /// <summary>
        /// Сброс пароля (по токену)
        /// </summary>
        Task<bool> ResetPasswordAsync(string token, string newPassword);

        /// <summary>
        /// Проверка токена
        /// </summary>
        Task<UserDto?> ValidateTokenAsync(string token);

        /// <summary>
        /// Получить текущего пользователя
        /// </summary>
        Task<UserDto?> GetCurrentUserAsync();
    }

    /// <summary>
    /// Результат аутентификации
    /// </summary>
    public class AuthResultDto
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public string? Token { get; set; }
        public UserDto? User { get; set; }
        public List<string>? Errors { get; set; }
    }
}