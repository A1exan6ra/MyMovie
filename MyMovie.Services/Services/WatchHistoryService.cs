using MyMovie.Common.Interfaces;

namespace MyMovie.Services.Services
{
    public class WatchHistoryService : IWatchHistoryService
    {
        private readonly IWatchHistoryRepository _historyRepository;
        private readonly IContinueWatchingRepository _continueWatchingRepository;

        public WatchHistoryService(
            IWatchHistoryRepository historyRepository,
            IContinueWatchingRepository continueWatchingRepository)
        {
            _historyRepository = historyRepository;
            _continueWatchingRepository = continueWatchingRepository;
        }

        public async Task<bool> AddToHistoryAsync(int userId, int movieId, int progressSeconds, bool isCompleted = false)
        {
            var history = new WatchHistory
            {
                UserId = userId,
                MovieId = movieId,
                WatchedAt = DateTime.UtcNow,
                ProgressSeconds = progressSeconds,
                ProgressPercentage = CalculatePercentage(progressSeconds, movieId),
                IsCompleted = isCompleted,
                DeviceInfo = "Windows PC" // В реальности брать из системы
            };

            await _historyRepository.AddAsync(history);

            // Обновляем или удаляем из "Продолжить просмотр"
            if (isCompleted)
            {
                await _continueWatchingRepository.RemoveAsync(userId, movieId);
            }
            else
            {
                await _continueWatchingRepository.AddOrUpdateAsync(new ContinueWatching
                {
                    UserId = userId,
                    MovieId = movieId,
                    ProgressSeconds = progressSeconds,
                    ProgressPercentage = CalculatePercentage(progressSeconds, movieId),
                    LastWatched = DateTime.UtcNow
                });
            }

            return true;
        }

        public async Task<bool> UpdateProgressAsync(int userId, int movieId, int progressSeconds, bool isCompleted = false)
        {
            return await AddToHistoryAsync(userId, movieId, progressSeconds, isCompleted);
        }

        public async Task<List<WatchHistoryDto>> GetUserHistoryAsync(int userId, int page = 1, int pageSize = 20)
        {
            var history = await _historyRepository.GetUserHistoryAsync(userId, pageSize);
            return history.Select(MapToDto).ToList();
        }

        public async Task<List<WatchHistoryDto>> GetTodayHistoryAsync(int userId)
        {
            var history = await _historyRepository.GetTodayHistoryAsync(userId);
            return history.Select(MapToDto).ToList();
        }

        public async Task<List<WatchHistoryDto>> GetYesterdayHistoryAsync(int userId)
        {
            var history = await _historyRepository.GetYesterdayHistoryAsync(userId);
            return history.Select(MapToDto).ToList();
        }

        public async Task<List<WatchHistoryDto>> GetThisWeekHistoryAsync(int userId)
        {
            var history = await _historyRepository.GetThisWeekHistoryAsync(userId);
            return history.Select(MapToDto).ToList();
        }

        public async Task<List<WatchHistoryDto>> GetThisMonthHistoryAsync(int userId)
        {
            var history = await _historyRepository.GetHistoryByDateAsync(userId, DateTime.UtcNow.AddDays(-30));
            return history.Select(MapToDto).ToList();
        }

        public async Task<List<WatchHistoryDto>> GetHistoryByDateAsync(int userId, DateTime date)
        {
            var history = await _historyRepository.GetHistoryByDateAsync(userId, date);
            return history.Select(MapToDto).ToList();
        }

        public async Task<bool> ClearAllHistoryAsync(int userId)
        {
            await _historyRepository.ClearUserHistoryAsync(userId);
            await _continueWatchingRepository.ClearUserContinueWatchingAsync(userId);
            return true;
        }

        public async Task<bool> RemoveFromHistoryAsync(int historyId)
        {
            var history = await _historyRepository.GetByIdAsync(historyId);
            if (history == null) return false;

            await _historyRepository.DeleteAsync(history);
            return true;
        }

        public async Task<Dictionary<DateTime, int>> GetWatchStatisticsAsync(int userId, int days = 30)
        {
            return await _historyRepository.GetWatchStatisticsAsync(userId, days);
        }

        private decimal CalculatePercentage(int progressSeconds, int movieId)
        {
            // В реальности нужно получать длительность фильма
            // Пока заглушка
            return Math.Round((progressSeconds / 7200m) * 100, 2);
        }

        private WatchHistoryDto MapToDto(WatchHistory history)
        {
            return new WatchHistoryDto
            {
                Id = history.Id,
                UserId = history.UserId,
                MovieId = history.MovieId,
                MovieTitle = history.Movie?.Title ?? "",
                MoviePosterUrl = history.Movie?.PosterUrl,
                WatchedAt = history.WatchedAt,
                ProgressSeconds = history.ProgressSeconds,
                ProgressPercentage = history.ProgressPercentage,
                IsCompleted = history.IsCompleted
            };
        }
    }
}