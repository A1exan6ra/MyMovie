using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace MyMovie.Common.Interfaces
{
    /// <summary>
    /// Базовый интерфейс репозитория
    /// </summary>
    /// <typeparam name="T">Тип сущности</typeparam>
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
        /// Удалить по ID
        /// </summary>
        Task DeleteByIdAsync(int id);

        /// <summary>
        /// Проверить существование
        /// </summary>
        Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate);

        /// <summary>
        /// Получить количество
        /// </summary>
        Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null);
    }
}