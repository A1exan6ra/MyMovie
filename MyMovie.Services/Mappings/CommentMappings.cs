using MyMovie.Common.Models;
using MyMovie.Common.DTOs;

namespace MyMovie.Services.Mappings
{
    public static class CommentMappings
    {
        /// <summary>
        /// Преобразование Comment → CommentDto
        /// </summary>
        public static CommentDto ToDto(this Comment comment)
        {
            if (comment == null) return null;

            return new CommentDto
            {
                Id = comment.Id,
                UserId = comment.UserId,
                UserName = comment.User?.Username,
                UserAvatarUrl = comment.User?.AvatarUrl,
                MovieId = comment.MovieId,
                ParentCommentId = comment.ParentCommentId,
                Content = comment.Content,
                CreatedAt = comment.CreatedAt,
                UpdatedAt = comment.UpdatedAt,
                Replies = comment.Replies?.Select(r => r.ToDto()).ToList()
            };
        }

        /// <summary>
        /// Преобразование списка Comment → список CommentDto
        /// </summary>
        public static List<CommentDto> ToDtoList(this IEnumerable<Comment> comments)
        {
            return comments?.Select(c => c.ToDto()).ToList() ?? new();
        }

        /// <summary>
        /// Создание Comment из запроса
        /// </summary>
        public static Comment FromRequest(int userId, int movieId, string content, int? parentCommentId = null)
        {
            return new Comment
            {
                UserId = userId,
                MovieId = movieId,
                ParentCommentId = parentCommentId,
                Content = content,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
        }
    }
}