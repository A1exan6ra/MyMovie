using MyMovie.Common.Models;
using MyMovie.Common.DTOs;

namespace MyMovie.Services.Mappings
{
    public static class RatingMappings
    {
        /// <summary>
        /// Преобразование UserRating → UserRatingDto
        /// </summary>
        public static UserRatingDto ToDto(this UserRating rating)
        {
            if (rating == null) return null;

            return new UserRatingDto
            {
                Id = rating.Id,
                UserId = rating.UserId,
                UserName = rating.User?.Username,
                MovieId = rating.MovieId,
                MovieTitle = rating.Movie?.Title,
                Rating = rating.Rating,
                Review = rating.Review,
                CreatedAt = rating.CreatedAt,
                UpdatedAt = rating.UpdatedAt
            };
        }

        /// <summary>
        /// Преобразование списка UserRating → список UserRatingDto
        /// </summary>
        public static List<UserRatingDto> ToDtoList(this IEnumerable<UserRating> ratings)
        {
            return ratings?.Select(r => r.ToDto()).ToList() ?? new();
        }

        /// <summary>
        /// Создание UserRating из запроса
        /// </summary>
        public static UserRating FromRequest(int userId, int movieId, int rating, string? review)
        {
            return new UserRating
            {
                UserId = userId,
                MovieId = movieId,
                Rating = rating,
                Review = review,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
        }
    }
}
