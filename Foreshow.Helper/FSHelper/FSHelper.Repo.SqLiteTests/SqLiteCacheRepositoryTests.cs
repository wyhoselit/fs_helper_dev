using Microsoft.VisualStudio.TestTools.UnitTesting;
using FSHelper.Repo.SqLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FSHelper.Repo.SqLite.Model;

namespace FSHelper.Repo.SqLite.Tests
{
    [TestClass()]
    public class SqLiteCacheRepositoryTests
    {
        static SqLiteCacheRepository  _cacheRepo;

        static SqLiteCacheRepositoryTests()
        {
            var cacheConfig = new SqLiteConfiguration(@".\db\cache.db");
            _cacheRepo = new SqLiteCacheRepository(cacheConfig);
        }
        
    [TestMethod()]
        public async Task GetAllCacheHistoriesScopeAsyncTest()
        {
            var allHistory = await _cacheRepo.GetAllCacheHistoriesScopeAsync();

            Console.WriteLine("Total {0}", allHistory.Count);

        }


    }
}