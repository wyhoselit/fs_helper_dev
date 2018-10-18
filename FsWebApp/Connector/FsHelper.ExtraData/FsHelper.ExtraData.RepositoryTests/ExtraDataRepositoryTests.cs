using System;
using System.Linq;
using System.Threading.Tasks;
using Foreshow.Helper;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FsHelper.ExtraData.Repository.Tests
{
    [TestClass]
    public class ExtraDataRepositoryTests
    {
        private readonly IExtraDataRepository repo = new ExtraDataRepository();

        [TestInitialize]
        public void ExtraDataInit()
        {
            repo.AddConfig(@"E:\Temp\healthExtra.csv");
            repo.AddConfig(@"E:\Temp\perfExtra.csv");
            repo.AddConfig("http://d1.foreshow.com.tw/fswebapp/extra/healthExtra.csv");

            repo.AddConfig("http://d1.foreshow.com.tw/fswebapp/extra/perfExtra.csv");
        }

        [TestMethod]
        public void ExtraDataRepositoryTest()
        {
            var repo = new ExtraDataRepository();

            Console.WriteLine($"version: {repo.AssemblyFileVersion}");

            Console.WriteLine($"Config: {repo.ExtraDataConfiguration.ToJson()}");
        }

        [TestMethod]
        public async Task GetLocalDataTest()
        {
            var repo = new ExtraDataRepository();
            repo.ExtraDataConfiguration.ExtraLocalFiles.Add(@"E:\Temp\extradata.csv");
            //repo.ExtraDataConfiguration.ExtraUrl = @"E:\Temp\extradata.csv";
            Console.WriteLine($"Config: {repo.ExtraDataConfiguration.ToJson()}");
            var returnData = await repo.GetUrlDataAsync();
            Console.WriteLine($"returnData: {returnData}");
            Assert.AreNotEqual(0, returnData.Count, returnData.ToJson());
        }

        [TestMethod]
        public async Task GetUrlDataTest()
        {
            var repo = new ExtraDataRepository();
            repo.ExtraDataConfiguration.ExtraUrls.Add("http://d1.foreshow.com.tw/fswebapp/extra/extradata.csv");
            Console.WriteLine($"Config: {repo.ExtraDataConfiguration.ToJson()}");
            var returnData = await repo.GetUrlDataAsync();
            Assert.AreNotEqual(0, returnData.Count, returnData.ToJson());
            foreach (var data in returnData.Take(100))
            {
                Console.WriteLine($"data: {data.ToJsonNullIgnore()}");
            }
        }

        [TestMethod]
        public async Task GetUrlHealthPerformanceDataTest()
        {
            var repo = new ExtraDataRepository();
            repo.ExtraDataConfiguration.ExtraUrls.Add("http://d1.foreshow.com.tw/fswebapp/extra/healthExtra.csv");
            repo.ExtraDataConfiguration.ExtraUrls.Add("http://d1.foreshow.com.tw/fswebapp/extra/perfExtra.csv");
            Console.WriteLine($"Config: {repo.ExtraDataConfiguration.ToJson()}");
            var returnData = await repo.GetUrlDataAsync();
            Assert.AreNotEqual(0, returnData.Count, returnData.ToJson());
            foreach (var data in returnData.Take(100))
            {
                Console.WriteLine($"data: {data.ToJsonNullIgnore()}");
            }
        }

        [TestMethod]
        public void GetUrlDataNullTest()
        {
            var repo = new ExtraDataRepository();
            Console.WriteLine($"Config: {repo.ExtraDataConfiguration.ToJson()}");
            Assert.AreEqual(null, repo.GetUrlDataAsync());
        }

        [TestMethod]
        public void GetExtraAllDataTest()
        {
            var data = repo.GetExtraAllData();
            Assert.AreNotEqual(0, data.Count, data.ToJson());

            Console.WriteLine($"Get {data.Count}");
        }
    }
}