// --------------------------------------------------------------------------------------------------------------------
// <copyright file="FsHelperCacheExtensions.cs" company="">
//   
// </copyright>
// <summary>
//   The fs helper cache extensions.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace FSHelper.Repo.SqLite
{
    #region

    using System;
    using System.Data.Entity;
    using System.Linq;
    using System.Linq.Expressions;
    using System.Reflection;

    using Foreshow.Helper;

    using FSHelper.Repo.SqLite.Model;

    using log4net;

    #endregion

    /// <summary>
    /// The fs helper cache extensions.
    /// </summary>
    public static class FsHelperCacheExtensions
    {
        /// <summary>
        /// The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// The to cache history.
        /// </summary>
        /// <param name="obj">
        /// The obj.
        /// </param>
        /// <param name="dataType">
        /// The data type.
        /// </param>
        /// <param name="duration">
        /// The duration.
        /// </param>
        /// <returns>
        /// The <see cref="CacheHistory"/>.
        /// </returns>
        public static CacheHistory ToCacheHistory(this object obj, string dataType, TimeSpan duration)
        {
            
                return new CacheHistory
                {
                    DataType = dataType,
                    //Data = obj.ToJsonNullIgnore(),
                    DataCompress = obj.GetType().IsSerializable ? obj.ToSerializer() : obj.ToJsonNullIgnore().GzipCompress(),
                    CacheToDateTime = DateTime.Now.Add(duration),
                    CacheToUnixTime = DateTime.Now.Add(duration).DateTimeToUnixTimestamp()
                };
            
        }

        /// <summary>
        /// The delete where.
        /// </summary>
        /// <param name="context">
        /// The context.
        /// </param>
        /// <param name="predicate">
        /// The predicate.
        /// </param>
        /// <typeparam name="TEntity">
        /// </typeparam>
        public static void DeleteWhere<TEntity>(
            this DbContext context, 
            Expression<Func<TEntity, bool>> predicate = null) where TEntity : class
        {
            // http://stackoverflow.com/questions/2519866/how-do-i-delete-multiple-rows-in-entity-framework-without-foreach
            var dbSet = context.Set<TEntity>();
            if (predicate != null)
            {
                dbSet.RemoveRange(dbSet.Where(predicate));
            }
            else
            {
                dbSet.RemoveRange(dbSet);
            }
        }

        /// <summary>
        /// The remove range.
        /// </summary>
        /// <param name="entities">
        /// The entities.
        /// </param>
        /// <param name="predicate">
        /// The predicate.
        /// </param>
        /// <typeparam name="TEntity">
        /// </typeparam>
        public static void RemoveRange<TEntity>(this DbSet<TEntity> entities, Expression<Func<TEntity, bool>> predicate)
            where TEntity : class
        {
            // http://stackoverflow.com/questions/30623096/enable-removerange-to-remove-by-predicate-on-entity
            if (predicate == null)
            {
                return;
            }

            try
            {
                var records = entities.Where(predicate).ToList();
                Logger.Debug("RemoveRange will Remove #" + records.Count);
                if (records.Count > 0)
                {
                    entities.RemoveRange(records);
                }
            }
            catch (Exception exp)
            {
                Logger.Error("RemoveRange Error".Add(exp.Message), exp);
            }
        }
    }
}