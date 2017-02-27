using System.Threading;

namespace FSHelper.Repo.SqLite
{
    #region

    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    using FSHelper.Repo.SqLite.Model;

    #endregion

    public partial interface ISqLiteCacheRepository
    {
        Task<T> GetAsync<T>(
            Func<Task<T>> getItemCallback,
            object dependsOn,
            TimeSpan duration,
            bool dataChanged = false) where T : class, new();

        Task<T> GetLastAsync<T>(Func<Task<T>> getItemCallback, 
            object dependsOn,
            TimeSpan duration) where T : class, new();

        Task<List<CacheHistory>> GetAllCacheHistoriesAsync();

        Task<List<CacheHistory>> GetAllCacheHistoriesAsyncCache();

        Task<List<CacheHistory>> GetAllCacheHistoriesAsync(CancellationToken ct);

        Task<List<CacheHistory>> GetAllCacheHistoriesAsyncCache(CancellationToken ct);

        Task<T> GetAsync<T>(
            Func<Task<T>> getItemCallback,
            object dependsOn,
            TimeSpan duration,
            CancellationToken ct,
            bool dataChanged = false) where T : class, new();

        Task<T> GetLastAsync<T>(Func<Task<T>> getItemCallback,
            object dependsOn,
            TimeSpan duration,
            CancellationToken ct) where T : class, new();
    }
}