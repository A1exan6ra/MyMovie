using System.Collections.Generic;
using System.Threading.Tasks;
using MyMovie.Common.DTOs;

namespace MyMovie.Common.Interfaces
{
    /// <summary>
    /// Интерфейс сервиса для работы с комментариями
    /// </summary>
    public interface ICommentService
    {
        /// <summary>
        /// Добавить комментарий к фильму
        /// </summary>
        Task<CommentDto?> AddCommentAsync(int userId, int movieId, string content, int? parentCommentId = null);

        /// <summary>
        /// Обновить комментарий
        /// </summary>
        Task<bool> UpdateCommentAsync(int commentId, string content);

        /// <summary>
        /// Удалить комментарий
        /// </summary>
        Task<bool> DeleteCommentAsync(int commentId);

        /// <summary>
        /// Получить комментарии к фильму
        /// </summary>
        Task<List<CommentDto>> GetMovieCommentsAsync(int movieId, int page = 1, int pageSize = 20);

        /// <summary>
        /// Получить ответы на комментарий
        /// </summary>
        Task<List<CommentDto>> GetCommentRepliesAsync(int commentId);

        /// <summary>
        /// Получить комментарии пользователя
        /// </summary>
        Task<List<CommentDto>> GetUserCommentsAsync(int userId);

        /// <summary>
        /// Получить количество комментариев к фильму
        /// </summary>
        Task<int> GetCommentsCountAsync(int movieId);
    }
}