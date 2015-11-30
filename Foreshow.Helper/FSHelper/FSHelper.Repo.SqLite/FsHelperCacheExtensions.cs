using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FSHelper.Repo.SqLite
{
    using System.Data.Entity;
    using System.Linq.Expressions;

    using Foreshow.Helper;
    using Foreshow.Helper.Model;

    using FSHelper.Repo.SqLite.Model;

    public static class FsHelperCacheExtensions
    {
        public static CacheHistory ToCacheHistory(this object obj)
        {
            return new CacheHistory()
                       {
                           DataType = obj.GetType().Name,
                           Data = obj.ToJson(JsonFormatting.None)
                       };
        }

        public static void DeleteWhere<TEntity>(this DbContext context, Expression<Func<TEntity, bool>> predicate = null)
        where TEntity : class
        {
        //http://stackoverflow.com/questions/2519866/how-do-i-delete-multiple-rows-in-entity-framework-without-foreach
            var dbSet = context.Set<TEntity>();
            if (predicate != null)
                dbSet.RemoveRange(dbSet.Where(predicate));
            else
                dbSet.RemoveRange(dbSet);
        }

        public static void RemoveRange<TEntity>(
       this System.Data.Entity.DbSet<TEntity> entities,
       System.Linq.Expressions.Expression<Func<TEntity, bool>> predicate)
       where TEntity : class
        {
            //http://stackoverflow.com/questions/30623096/enable-removerange-to-remove-by-predicate-on-entity
            if (predicate == null) return;

            var records = entities
                .Where(predicate)
                .ToList();
            if (records.Count > 0)
                entities.RemoveRange(records);
        }

    }
}
