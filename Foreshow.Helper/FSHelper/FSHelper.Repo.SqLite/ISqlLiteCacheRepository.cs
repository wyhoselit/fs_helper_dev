using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace FSHelper.Repo.SqLite
{
    using System.Linq.Expressions;

    using Foreshow.Helper.Model;

    using FSHelper.Repo.SqLite.Model;

    public interface ISqlLiteCacheRepository
    {
        T GetOrSet<T>(Func<T> getItemCallBack, object dependsOn, TimeSpan duration, bool isDataChanged = false) where T : class, new();


        List<CacheHistory> GetAllCacheHistories();

        OperationStatus CacheHistoryDbClean(string dataType);

        OperationStatus SaveCacheHistory(Object cacheObj);

        OperationStatus DeleteCacheHistory(long historyId);

        OperationStatus DeleteCacheHistories(Expression<Func<CacheHistory, bool>> predicate);

        SqLiteConfiguration SqLiteConfiguration { get; }

        string AssemblyFileVersion { get; }

        object GetLastCacheData<T>(string cacheKey)
            where T : class, new();
    }
}
