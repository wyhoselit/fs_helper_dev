using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper.Repository.Entity;
using FSHelper.Repo.SqLite;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace FSHelper.Repo.SqLite.Tests
{
    using Foreshow.Helper;

    using FSHelper.Repo.SqLite.Model;

    [TestClass()]
    public class SqlLiteCacheRepositoryTests
    {

        [TestMethod]
        public void SQLiteCacheListTest()
        {
            var cacheConfig = new SqLiteConfiguration(@"E:\Projects\FSHelper.Dev\Foreshow.Helper\FSHelper.Nagios\Nagios.Tests\FSHelper.Nagios.RepositoryTests\bin\Debug\.Cache\Nagios-localhost-3306-nagios.db");

            //var dbContextScopeFactory = new DbContextScopeFactory();
            //var ambientDbContextLocator = new AmbientDbContextLocator();


            var cacheRepo = new SqLiteCacheRepository(cacheConfig);
           
                var unixTime = DateTime.Now.DateTimeToUnixTimestamp();
                var allCache = cacheRepo.GetAllCacheHistories();
                foreach (var cacheHistory in allCache)
                {
                    Console.WriteLine("{0} = {4}({1}) < {5}({2})? {3}",
                        cacheHistory.DataType,
                        cacheHistory.CacheToUnixTime,
                        unixTime,
                        (cacheHistory.CacheToUnixTime < unixTime),
                        cacheHistory.CacheToUnixTime.UnixTimestampToDateTime(),
                        unixTime.UnixTimestampToDateTime()
                    );
               
                //var cacheTimeQuery = allCache.Where(d => d.CacheToUnixTime < unixTime);
                
                //foreach (var cacheHistory in cacheTimeQuery)
                //{
                //    cacheRepo.CacheHistoryDbClean(cacheHistory.DataType);
                //    Console.WriteLine("{0} {1}", 
                //        cacheHistory.CacheToDateTime, 
                //        cacheHistory.DataType);
                //}
            }
        }

        [TestMethod()]
        public void SqlLiteCacheRepositoryTest()
        {
            var cacheConfig =new SqLiteConfiguration(@".\db\cache.db");
            var cacheRepo = new SqLiteCacheRepository(cacheConfig);
            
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

        [TestMethod()]
        public void GetOrSetTest()
        {
            var cacheConfig =new SqLiteConfiguration(@".\db\cache.db");
            var cacheRepo = new SqLiteCacheRepository(cacheConfig);
               var test = cacheRepo.GetOrSet(
                   () =>
                       { return cacheConfig; },
                       "caheConfig",
                       TimeSpan.FromMinutes(5)
                   );
                Console.WriteLine(test.ToJson());
            
        }

        [TestMethod()]
        public async Task GetAsyncTest()
        {
            var cacheConfig = new SqLiteConfiguration(@".\db\cache.db");
            var cacheRepo = new SqLiteCacheRepository(cacheConfig);
                var test = await cacheRepo.GetAsync(
                    () =>
                        { return this.SqLiteConfigAsync(); },
                        "caheConfig",
                        TimeSpan.FromMinutes(5)
                    );
                Console.WriteLine(test.ToJson());
            
        }


        public async Task<SqLiteConfiguration> SqLiteConfigAsync()
        {
            var cacheConfig = new SqLiteConfiguration(@".\db\cache.db");
            await Task.Delay(5000);
            return cacheConfig;
        }
    }
}
