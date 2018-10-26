using System;
using System.Collections.Generic;
using System.IO;
using Foreshow.Helper;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FsWeb.Repository.Tests
{
    [TestClass]
    public class WebAppRepositoryGeneralConfigTests
    {
        private static IWebAppRepository _webAppRepo;

        [TestInitialize]
        public void TestInitSetup()
        {
            var dbPath = Path.Combine("App_Data", "webAppGeneralConfig.db");
            //if (File.Exists(dbPath)) File.Delete(dbPath);
            _webAppRepo = new WebAppRepository(dbPath);
        }

        [TestMethod]
        public void GetExtraDataConfigTest()
        {
            var config = _webAppRepo.GetExtraDataConfig();
            //{"cacheMinute":"30","other":"Test"}
            Console.WriteLine(config.ToJson());
        }

        [TestMethod]
        public void JsonToDictionaryTest()
        {
            var config = @"{""cacheMinute"":""30"",""other"":""Test""}".FromJson<Dictionary<string, string>>();

            foreach (var c in config)
            {
                Console.WriteLine($"{c.Key} = {c.Value}");
            }
        }

        [TestMethod]
        public void SaveExtraDataConfigTest()
        {
            var config = new Dictionary<string, string>();
            config.Add("cacheMinute", "50");
            var result = _webAppRepo.SaveExtraDataConfig(config);

            Assert.AreEqual(true, result.Status, result.ToJson());
        }
    }
}