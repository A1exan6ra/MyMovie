using MyMovie.Common.Models;

namespace MyMovie.DataAccess.Repositories.Interfaces
{
    /// <summary>
    /// Интерфейс репозитория для работы с комментариями
    /// </summary>
    public interface ICommentRepository : IRepository<Comment>
    {
        /// <summary>
        /// Получить комментарии к фильму (с пагинацией)
        /// </summary>
        Task<IEnumerable<Comment>> GetMovieCommentsAsync(int movieId, int page = 1, int pageSize = 20);

        /// <summary>
        /// Получить ответы на комментарий
        /// </summary>
        Task<IEnumerable<Comment>> GetCommentRepliesAsync(int commentId);

        /// <summary>
        /// Получить комментарии пользователя
        /// </summary>
        Task<IEnumerable<Comment>> GetUserCommentsAsync(int userId);

        /// <summary>
        /// Получить количество комментариев к фильму
        /// </summary>
        Task<int> GetCommentsCountAsync(int movieId);

        /// <summary>
        /// Удалить комментарий со всеми ответами
        /// </summary>
        Task DeleteCommentWithRepliesAsync(int commentId);
    }
}