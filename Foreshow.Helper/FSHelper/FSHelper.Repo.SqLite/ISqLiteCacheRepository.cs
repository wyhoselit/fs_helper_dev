using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Foreshow.Helper.Model;
using FSHelper.Repo.SqLite.Model;

namespace FSHelper.Repo.SqLite
{
    #region

    

    #endregion

    public partial interface ISqLiteCacheRepository
    {
        string AssemblyFileVersion { get; }
        SqLiteConfiguration SqLiteConfiguration { get; }
        OperationStatus CacheHistoryDbClean(string dataType);
        OperationStatus DeleteCacheHistories(Expression<Func<CacheHistory, bool>> predicate);
        OperationStatus DeleteCacheHistory(long historyId);
        List<CacheHistory> GetAllCacheHistories();
        T GetLastCacheData<T>(string cacheKey) where T : class, new();

        T GetOrSet<T>(Func<T> getItemCallBack, object dependsOn, TimeSpan duration, bool isDataChanged = false)
            where T : class, new();

        OperationStatus SaveCacheHistory(object cacheObj);
        T GetLast<T>(Func<T> getItemCallBack, object dependsOn) where T : class, new();
        T GetLast<T>(object dependsOn) where T : class, new();
        List<CacheInformation> CleanCacheHistory();
        List<CacheInformation> GetCacheInformations();
        void Dispose();

    }
}