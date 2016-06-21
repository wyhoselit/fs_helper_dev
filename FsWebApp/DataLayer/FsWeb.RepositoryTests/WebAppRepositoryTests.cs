using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CsQuery.ExtensionMethods;
using FsWeb.Models.ViewModels;
using FsWeb.Repository;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace FsWeb.Repository.Tests
{
    using System.Dynamic;
    using System.IO;

    using Foreshow.Helper;
    using Foreshow.Helper.Model;

    using FsWeb.Models;

    [TestClass()]
    public class WebAppRepositoryTests
    {
        private static IWebAppRepository _webAppRepo;

        [TestInitialize]
        public void TestInitSetup()
        {
            var dbPath = Path.Combine("App_Data", "webAppConfig.db");
            if (File.Exists(dbPath)) File.Delete(dbPath);
            _webAppRepo = new WebAppRepository(dbPath);

        }

        [TestMethod]
        public async Task GetFsDashboardConfigTest()
        {
            Dictionary<string, string> config = _webAppRepo.GetFsDashboardConfigCache();
            foreach (var keylist in config)
            {
                Console.WriteLine(keylist.Key + ":" + keylist.Value);
            }
            Console.WriteLine("CachePath: " + config["CachePath"]);

        }

        [TestMethod()]
        public void WebAppRepositoryInitTest()
        {
            var config = _webAppRepo.GetAllRepositoryConfigs();
            Console.WriteLine(config.ToJson());

        }

        [TestMethod()]
        public void SaveWebAppRepositoryConfigTest()
        {
            var config = _webAppRepo.GetRepositoryConfig();
            config.DbCacheMinute++;
            var saved = _webAppRepo.SaveWebAppRepositoryConfig(config);
            Assert.AreEqual(true, saved.Status, saved.Message);
            Console.WriteLine(_webAppRepo.GetRepositoryConfig().ToJsonNullIgnore());

        }

        [TestMethod()]
        public void SaveFsDashboardConfigTest()
        {
            var config = _webAppRepo.GetFsDashboardConfig();
            Console.WriteLine(config.ToJsonNullIgnore());
            config["RepoCacheMinute"] = (config["RepoCacheMinute"].ToInt32() + 1).ToString();

            var saved = _webAppRepo.SaveFsDashboardConfig(config);

            Assert.AreEqual(true, saved.Status, saved.Message);

            Console.WriteLine(saved.Data.ToJsonNullIgnore());
        }

        [TestMethod()]
        public void GetFsDashboardConfigCacheTest()
        {
            var config = _webAppRepo.GetFsDashboardConfigCache();
            Console.WriteLine(config.ToJsonNullIgnore());

        }
        [TestMethod()]
        public void GetFsDashboardConfigObjectTest()
        {
            ExpandoObject config = _webAppRepo.GetFsDashboardConfigObject() as ExpandoObject;
            Console.WriteLine(config.ToJsonNullIgnore());
            //Console.WriteLine(config.version);
        }

        [TestMethod()]
        public void GetAllRepositoryConfigsScopeTest()
        {
            var config = _webAppRepo.GetAllRepositoryConfigsScope();
            Console.WriteLine(config.ToJson());
        }

        [TestMethod()]
        public void SaveWebAppRepositoryConfigScopeTest()
        {
            WebAppRepositoryConfig config = _webAppRepo.GetRepositoryConfigScope();
            Console.WriteLine(config.ToJsonNullIgnore());
            config.DbCacheMinute++;

            var saved = _webAppRepo.SaveWebAppRepositoryConfigScope(config);

            Assert.AreEqual(true, saved.Status, saved.Message);

            Console.WriteLine(saved.Data.ToJsonNullIgnore());
        }

        [TestMethod()]
        public void SaveSitescopeConnectorConfigTest()
        {

        }
    }
}
