namespace FSHelper.Repo.SqLite
{
    #region

    using System;
    using System.Collections.Generic;
    using System.Linq.Expressions;
    using System.Threading.Tasks;

    using Foreshow.Helper.Model;

    using FSHelper.Repo.SqLite.Model;

    #endregion

    public interface ISqlLiteCacheRepository
    {
        string AssemblyFileVersion { get; }

        SqLiteConfiguration SqLiteConfiguration { get; }

        OperationStatus CacheHistoryDbClean(string dataType);

        OperationStatus DeleteCacheHistories(Expression<Func<CacheHistory, bool>> predicate);

        OperationStatus DeleteCacheHistory(long historyId);

        List<CacheHistory> GetAllCacheHistories();

        Task<T> GetAsync<T>(
            Func<Task<T>> getItemCallback,
            object dependsOn,
            TimeSpan duration,
            bool dataChanged = false) where T : class, new();

        object GetLastCacheData<T>(string cacheKey) where T : class, new();

        T GetOrSet<T>(Func<T> getItemCallBack, object dependsOn, TimeSpan duration, bool isDataChanged = false)
            where T : class, new();

        OperationStatus SaveCacheHistory(Object cacheObj);

        T GetLast<T>(Func<T> getItemCallBack, object dependsOn) where T : class, new();
    }
}