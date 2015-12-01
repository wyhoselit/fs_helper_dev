using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FSHelper.Repo.SqLite;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace FSHelper.Repo.SqLite.Tests
{
    using Foreshow.Helper;

    using FSHelper.Repo.SqLite.Model;

    [TestClass()]
    public class SqlLiteCacheRepositoryTests
    {
        [TestMethod()]
        public void SqlLiteCacheRepositoryTest()
        {
            var cacheConfig =new SqLiteConfiguration(@".\db\cache.db");
            using (var cacheRepo = new SqlLiteCacheRepository(cacheConfig))
            {
                var allHistory = cacheRepo.GetAllCacheHistories();
                var lastId = allHistory.OrderByDescending(r => r.CacheToDateTime).First().Id;

                cacheRepo.DeleteCacheHistories(s => s.Id < lastId);

                cacheRepo.SaveCacheHistory(cacheConfig);

                allHistory = cacheRepo.GetAllCacheHistories();

                foreach (var cacheHistory in allHistory)
                {
                    Console.WriteLine(cacheHistory);
                }
            }
           
        }

        [TestMethod()]
        public void GetOrSetTest()
        {
            var cacheConfig =new SqLiteConfiguration(@".\db\cache.db");
            using (var cacheRepo = new SqlLiteCacheRepository(cacheConfig))
            {
               var test = cacheRepo.GetOrSet(
                   () =>
                       { return cacheConfig; },
                       "caheConfig",
                       TimeSpan.FromMinutes(5)
                   );
                Console.WriteLine(test.ToJson());
            }
        }
    }
}
