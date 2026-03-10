using System.Linq.Expressions;

namespace MyMovie.DataAccess.Repositories.Interfaces
{
    /// <summary>
    /// Базовый интерфейс репозитория
    /// </summary>
    /// <typeparam name="T">Тип сущности (модель)</typeparam>
    public interface IRepository<T> where T : class
    {
        /// <summary>
        /// Получить сущность по ID
        /// </summary>
        Task<T?> GetByIdAsync(int id);

        /// <summary>
        /// Получить все сущности
        /// </summary>
        Task<IEnumerable<T>> GetAllAsync();

        /// <summary>
        /// Найти сущности по условию
        /// </summary>
        Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);

        /// <summary>
        /// Получить первую сущность по условию или null
        /// </summary>
        Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate);

        /// <summary>
        /// Добавить сущность
        /// </summary>
        Task<T> AddAsync(T entity);

        /// <summary>
        /// Добавить несколько сущностей
        /// </summary>
        Task AddRangeAsync(IEnumerable<T> entities);

        /// <summary>
        /// Обновить сущность
        /// </summary>
        Task UpdateAsync(T entity);

        /// <summary>
        /// Удалить сущность
        /// </summary>
        Task DeleteAsync(T entity);

        /// <summary>
        /// Проверить существование по условию
        /// </summary>
        Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate);

        /// <summary>
        /// Получить количество записей
        /// </summary>
        Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null);
    }
}