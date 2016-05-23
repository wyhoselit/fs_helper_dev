using Microsoft.VisualStudio.TestTools.UnitTesting;
using FSHelper.Repo.SqLite;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using FSHelper.Repo.SqLite.Model;

namespace FSHelper.Repo.SqLite.Tests
{
    [TestClass()]
    public class SqLiteCacheRepositoryTests
    {
        static SqLiteCacheRepository  _cacheRepo;
        
        [TestInitialize]
        public void TestInit()
        {
            _cacheRepo = new SqLiteCacheRepository(@".\db\cache.db");
            if(File.Exists(_cacheRepo.SqLiteConfiguration.DbPath))
            {
                File.Delete(_cacheRepo.SqLiteConfiguration.DbPath); //clean.
            }
            _cacheRepo.SaveCacheHistory(_cacheRepo.SqLiteConfiguration);

        }

        [TestMethod()]
        public void SqLiteCacheRepositoryTest()
        {
            var allHistory = _cacheRepo.GetAllCacheHistories();
            
            var lastId = allHistory.OrderByDescending(r => r.CacheToDateTime).First().Id;

            _cacheRepo.DeleteCacheHistories(s => s.Id < lastId);

            _cacheRepo.SaveCacheHistory(_cacheRepo.SqLiteConfiguration);
            _cacheRepo.SaveCacheHistory(OperationStatus.CreateFromException("Test", new ArgumentNullException()));
            allHistory = _cacheRepo.GetAllCacheHistories();

            foreach (var cacheHistory in allHistory)
            {
                //Console.WriteLine(cacheHistory);
            }

            var oCache = allHistory.Where(w => w.DataType == "Foreshow.Helper.Model.OperationStatus").FirstOrDefault();
            if(oCache != null)
            {
                var data = oCache.DataCompress.FromSerializer<OperationStatus>();
                Console.WriteLine(data.ToJsonNullIgnore());


            }
            

        }

        [TestMethod()]
        public void GetOrSetTest()
        {
            var cacheRepo = new SqLiteCacheRepository(@".\db\cache.db");
            var test = cacheRepo.GetOrSet(
                () =>
                { return cacheRepo.SqLiteConfiguration; },
                    "caheConfig",
                    TimeSpan.FromMinutes(5)
                );
            Console.WriteLine(test.ToJson());

        }

        [TestMethod()]
        public async Task GetAsyncTest()
        {
            var cacheRepo = new SqLiteCacheRepository(@".\db\cache.db");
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

        [TestMethod()]
        public async Task GetAllCacheHistoriesScopeAsyncTest()
        {
            var allHistory = await _cacheRepo.GetAllCacheHistoriesScopeAsync();

            Console.WriteLine("Total {0}", allHistory.Count);

        }


        [TestMethod]
        public void TestKey()
        {
            Console.WriteLine(MethodBase.GetCurrentMethod().Name);
            
            var test = GetCacheKey(
               () =>
               {
                   return "test";
               }
           ,
                   this.GetType().FullName + MethodBase.GetCurrentMethod().Name);
            Console.WriteLine(test);

            test = GetCacheKey(
               () =>
               {
                   object hello = null;
                   var a = 1 + 3;
                   return hello;
               }
           ,
                   this.GetType().FullName + MethodBase.GetCurrentMethod().Name);
            Console.WriteLine(test);

            test = GetCacheKey(
               () =>
               {
                   object hello = new object();
                   return hello;
               }
           ,
                   this.GetType().FullName + MethodBase.GetCurrentMethod().Name);
            Console.WriteLine(test);
            
        }
        private string GetCacheKey<T>(Func<T> getItemCallBack, object dependsOn) where T : class
        {
            Console.WriteLine(MethodBase.GetCurrentMethod().Name);
            Console.WriteLine(getItemCallBack.GetType().FullName);
            Console.WriteLine(dependsOn.ToJsonNullIgnore());
            //Console.WriteLine((getItemCallBack.GetType().FullName + dependsOn.ToJsonNullIgnore()).HashSha1());
            return (getItemCallBack.GetType().FullName + dependsOn.ToJsonNullIgnore()).HashSha1();
        }

    }
}