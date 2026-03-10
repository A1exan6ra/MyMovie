using MyMovie.Common.Interfaces;
using MyMovie.Services.Helpers;

namespace MyMovie.Services.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly IUserRepository _userRepository;

        public AuthenticationService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<AuthResultDto> LoginAsync(LoginDto loginDto)
        {
            try
            {
                // Ищем пользователя по email
                var user = await _userRepository.GetByEmailAsync(loginDto.Email);

                if (user == null)
                {
                    return new AuthResultDto
                    {
                        Success = false,
                        Message = ErrorMessages.UserNotFound
                    };
                }

                // Проверяем, активен ли аккаунт
                if (!user.IsActive)
                {
                    return new AuthResultDto
                    {
                        Success = false,
                        Message = ErrorMessages.AccountBlocked
                    };
                }

                // Проверяем пароль через BCrypt
                bool isValidPassword = PasswordHelper.VerifyPassword(loginDto.Password, user.PasswordHash);

                if (!isValidPassword)
                {
                    return new AuthResultDto
                    {
                        Success = false,
                        Message = ErrorMessages.InvalidCredentials
                    };
                }

                // Обновляем время последнего входа
                await _userRepository.UpdateLastLoginAsync(user.Id);

                // Возвращаем успешный результат
                return new AuthResultDto
                {
                    Success = true,
                    Message = "Вход выполнен успешно",
                    User = new UserDto
                    {
                        Id = user.Id,
                        Username = user.Username,
                        Email = user.Email,
                        AvatarUrl = user.AvatarUrl,
                        SubscriptionType = user.SubscriptionType,
                        CreatedAt = user.CreatedAt,
                        PushNotificationsEnabled = user.PushNotificationsEnabled,
                        EmailDigestEnabled = user.EmailDigestEnabled,
                        RemindersEnabled = user.RemindersEnabled,
                        ThemeMode = user.ThemeMode,
                        AccentColor = user.AccentColor,
                        AutoSaveHistory = user.AutoSaveHistory,
                        TwoFactorEnabled = user.TwoFactorEnabled
                    }
                };
            }
            catch (Exception ex)
            {
                return new AuthResultDto
                {
                    Success = false,
                    Message = $"Ошибка при входе: {ex.Message}"
                };
            }
        }

        public async Task<AuthResultDto> RegisterAsync(RegisterDto registerDto)
        {
            try
            {
                // Валидация входных данных
                if (registerDto == null)
                {
                    return new AuthResultDto
                    {
                        Success = false,
                        Message = "Данные регистрации не заполнены"
                    };
                }

                // Проверка уникальности email
                if (!await _userRepository.IsEmailUniqueAsync(registerDto.Email))
                {
                    return new AuthResultDto
                    {
                        Success = false,
                        Message = ErrorMessages.EmailAlreadyExists
                    };
                }

                // Проверка уникальности имени пользователя
                if (!await _userRepository.IsUsernameUniqueAsync(registerDto.Username))
                {
                    return new AuthResultDto
                    {
                        Success = false,
                        Message = ErrorMessages.UsernameAlreadyExists
                    };
                }

                // Проверка сложности пароля (опционально)
                if (registerDto.Password.Length < 6)
                {
                    return new AuthResultDto
                    {
                        Success = false,
                        Message = ErrorMessages.PasswordTooShort
                    };
                }

                // Хешируем пароль через BCrypt
                string passwordHash = PasswordHelper.HashPassword(registerDto.Password);

                // Создаём нового пользователя
                var user = new User
                {
                    Username = registerDto.Username,
                    Email = registerDto.Email,
                    PasswordHash = passwordHash,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true,
                    SubscriptionType = "Free", // По умолчанию бесплатный
                    PushNotificationsEnabled = true,
                    EmailDigestEnabled = false,
                    RemindersEnabled = true,
                    ThemeMode = "Dark",
                    AccentColor = "#00BFFF",
                    AutoSaveHistory = true,
                    TwoFactorEnabled = false
                };

                // Сохраняем в базу данных
                var createdUser = await _userRepository.AddAsync(user);

                // Возвращаем успешный результат
                return new AuthResultDto
                {
                    Success = true,
                    Message = "Регистрация успешна",
                    User = new UserDto
                    {
                        Id = createdUser.Id,
                        Username = createdUser.Username,
                        Email = createdUser.Email,
                        SubscriptionType = createdUser.SubscriptionType,
                        CreatedAt = createdUser.CreatedAt
                    }
                };
            }
            catch (Exception ex)
            {
                return new AuthResultDto
                {
                    Success = false,
                    Message = $"Ошибка при регистрации: {ex.Message}"
                };
            }
        }

        public async Task<bool> LogoutAsync(int userId)
        {
            // В реальном приложении здесь может быть инвалидация токена
            // Пока просто возвращаем успех
            return await Task.FromResult(true);
        }

        public async Task<bool> ChangePasswordAsync(int userId, ChangePasswordDto changePasswordDto)
        {
            try
            {
                // Получаем пользователя
                var user = await _userRepository.GetByIdAsync(userId);
                if (user == null)
                    return false;

                // Проверяем старый пароль
                bool isValidOldPassword = PasswordHelper.VerifyPassword(changePasswordDto.CurrentPassword, user.PasswordHash);
                if (!isValidOldPassword)
                    return false;

                // Проверяем, что новый пароль не совпадает со старым
                if (changePasswordDto.CurrentPassword == changePasswordDto.NewPassword)
                    return false;

                // Хешируем новый пароль
                string newPasswordHash = PasswordHelper.HashPassword(changePasswordDto.NewPassword);

                // Обновляем пароль
                user.PasswordHash = newPasswordHash;
                await _userRepository.UpdateAsync(user);

                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> ForgotPasswordAsync(string email)
        {
            // Здесь должна быть логика отправки email с токеном сброса
            // Пока заглушка
            var user = await _userRepository.GetByEmailAsync(email);
            return user != null;
        }

        public async Task<bool> ResetPasswordAsync(string token, string newPassword)
        {
            // Здесь должна быть логика проверки токена и сброса пароля
            // Пока заглушка
            try
            {
                // В реальности нужно найти пользователя по токену
                // string hash = PasswordHelper.HashPassword(newPassword);
                // ... обновление пароля ...

                return await Task.FromResult(true);
            }
            catch
            {
                return false;
            }
        }

        public async Task<UserDto?> ValidateTokenAsync(string token)
        {
            // Здесь должна быть логика валидации JWT токена
            // Пока заглушка
            return await Task.FromResult<UserDto?>(null);
        }

        public async Task<UserDto?> GetCurrentUserAsync()
        {
            // Этот метод будет получать текущего пользователя из контекста
            // Пока заглушка
            return await Task.FromResult<UserDto?>(null);
        }
    }
}