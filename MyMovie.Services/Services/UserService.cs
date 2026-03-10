using MyMovie.Common.Interfaces;

namespace MyMovie.Services.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<UserDto?> GetUserByIdAsync(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null) return null;

            return new UserDto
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
                AutoSaveHistory = user.AutoSaveHistory
            };
        }

        public async Task<UserDto?> GetUserByEmailAsync(string email)
        {
            var user = await _userRepository.GetByEmailAsync(email);
            if (user == null) return null;

            return new UserDto
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email
            };
        }

        public async Task<UserDto?> GetUserByUsernameAsync(string username)
        {
            var user = await _userRepository.GetByUsernameAsync(username);
            if (user == null) return null;

            return new UserDto
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email
            };
        }

        public async Task<List<UserDto>> GetAllUsersAsync()
        {
            var users = await _userRepository.GetAllAsync();
            return users.Select(u => new UserDto
            {
                Id = u.Id,
                Username = u.Username,
                Email = u.Email,
                SubscriptionType = u.SubscriptionType,
                IsActive = u.IsActive
            }).ToList();
        }

        public async Task<UserDto> CreateUserAsync(RegisterDto registerDto)
        {
            var user = new User
            {
                Username = registerDto.Username,
                Email = registerDto.Email,
                PasswordHash = registerDto.Password, // Временно!
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            var created = await _userRepository.AddAsync(user);

            return new UserDto
            {
                Id = created.Id,
                Username = created.Username,
                Email = created.Email
            };
        }

        public async Task<bool> UpdateUserAsync(int id, UserDto userDto)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null) return false;

            user.Username = userDto.Username;
            user.Email = userDto.Email;
            user.AvatarUrl = userDto.AvatarUrl;
            user.PushNotificationsEnabled = userDto.PushNotificationsEnabled;
            user.EmailDigestEnabled = userDto.EmailDigestEnabled;
            user.RemindersEnabled = userDto.RemindersEnabled;
            user.ThemeMode = userDto.ThemeMode;
            user.AccentColor = userDto.AccentColor;
            user.AutoSaveHistory = userDto.AutoSaveHistory;

            await _userRepository.UpdateAsync(user);
            return true;
        }

        public async Task<bool> DeleteUserAsync(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null) return false;

            await _userRepository.DeleteAsync(user);
            return true;
        }

        public async Task<bool> UpdateAvatarAsync(int userId, string avatarUrl)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null) return false;

            user.AvatarUrl = avatarUrl;
            await _userRepository.UpdateAsync(user);
            return true;
        }

        public async Task<bool> UpdateSubscriptionAsync(int userId, string subscriptionType, DateTime? expiryDate)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null) return false;

            user.SubscriptionType = subscriptionType;
            user.SubscriptionExpiryDate = expiryDate;
            await _userRepository.UpdateAsync(user);
            return true;
        }

        public async Task<UserStatisticsDto> GetUserStatisticsAsync(int userId)
        {
            // Заглушка, позже реализуем
            return new UserStatisticsDto
            {
                TotalMoviesWatched = 0,
                TotalWatchTimeMinutes = 0,
                PlaylistsCount = 0,
                RatingsCount = 0,
                CommentsCount = 0
            };
        }
    }
}