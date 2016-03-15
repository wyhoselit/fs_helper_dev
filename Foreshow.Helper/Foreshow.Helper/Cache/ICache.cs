namespace Foreshow.Helper
{
    #region

    using System;
    using System.Threading.Tasks;

    #endregion

    public interface ICache
    {
        //http://stackoverflow.com/questions/343899/how-to-cache-data-in-a-mvc-application/349111#349111
        T GetOrSet<T>(Func<T> getItemCallback, object dependsOn, TimeSpan duration, bool dataChanged = false)
            where T : class, new();
        Task<T> GetOrSetAsync<T>(Func<T> getItemCallback, object dependsOn, TimeSpan duration, bool dataChanged = false)
            where T : class, new();

        T GetOrSet<T>(string cacheKey, Func<T> getItemCallback, TimeSpan duration) where T : class;
    }
}