using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FsWeb.Repository;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using FsWeb.Models.ViewModels;
using Foreshow.Helper;
using Foreshow.Helper.Model;
using FsWeb.Repository.SiteScope.Helpers;
using FsHelper.SiteScope.Model;
using FsWeb.Models;

namespace FsWeb.RepositoryTests
{
	[TestClass]
    public class WebAppRepoSitescopeTests
    {
        private static IWebAppRepository _webAppRepo;

        [TestInitialize]
        public void TestInitSetup()
        {
            var dbPath = Path.Combine("App_Data", "webAppConfig.db");
            //if (File.Exists(dbPath)) File.Delete(dbPath);
            _webAppRepo = new WebAppRepository(dbPath);
        }


        //[TestMethod]
        //public async Task ConfigMapperTest()
        //{

        //    var config = new SiteScopeConfiguration();
        //    config.ApiUrl = "http://";
        //    config.Username = "admin";
        //    config.Password = "admin";
        //    config.AgeInMinute = 16;
        //    Console.WriteLine(config.ToJson());
        //    var connector = SitescopeAutoMapperConfig.Mapper
        //        .Map<SiteScopeConfiguration, SitescopeConnectorConfiguration>
        //        (config);
        //    Console.WriteLine("Connector Convert");
        //     Console.WriteLine(connector.ToJson());
        //    var convertconfig = SitescopeAutoMapperConfig.Mapper
        //        .Map<SitescopeConnectorConfiguration,SiteScopeConfiguration >
        //        (connector);
        //    Console.WriteLine("Config Convert");
        //    Console.WriteLine(convertconfig.ToJson());
        //}

        [TestMethod]
        public async Task SaveAddConfigurationTest()
        {

            var config = new SitescopeConnectorConfigView();
            config.Server = "http://";
            config.Username = "admin";
            config.Password = "admin";
            config.AgeInMinute = 16;
            var save = _webAppRepo.SaveSitescopeConnectorConfig(config);


            Assert.AreEqual(true, save.Status, save.Message);
            Console.WriteLine(save.Data.ToJson());
			
        }


        [TestMethod]
        public async Task GetAllConfigurationTest()
        {
            var configs = _webAppRepo.GetAllSitescopeConnectorConfigurations();
			if(configs.Count < 1)
			{
               await  SaveAddConfigurationTest();
                configs = _webAppRepo.GetAllSitescopeConnectorConfigurations();
            }
            Assert.AreNotEqual(0, configs.Count, configs.ToJsonNullIgnore());
            Console.WriteLine(configs.ToJsonNullIgnore());
        }

        [TestMethod]
        public async Task SaveUpdateTaskConfigurationTest()
        {
            var configs = _webAppRepo.GetAllSitescopeConnectorConfigurations();
			if(configs.Count < 1)
			{
                await SaveAddConfigurationTest();
                configs = _webAppRepo.GetAllSitescopeConnectorConfigurations();
			}
			Assert.AreNotEqual(0, configs.Count, configs.ToJsonNullIgnore());
            var config = configs.FirstOrDefault();
            var currentActive = config.Active;
            Console.WriteLine(config.ToJsonNullIgnore());

            config.Active = !config.Active;
			
            OperationStatus saved = _webAppRepo.SaveSitescopeConnectorConfig(config);

            Assert.AreEqual(true, saved.Status, saved.Message);
            var savedData = (SitescopeConnectorConfigView) saved.Data;
			Assert.AreNotEqual(currentActive, savedData.Active);
            Console.WriteLine("return Data: ".Add(saved.Data.ToJsonNullIgnore()));
        }

        [TestMethod]
        public async Task GetConnectorConfigTest()
        {
            var configs = _webAppRepo.GetAllSitescopeConnectorConfigurations();
            if (configs.Count < 1)
            {
                await SaveAddConfigurationTest();
                configs = _webAppRepo.GetAllSitescopeConnectorConfigurations();
            }

            Assert.AreNotEqual(0, configs.Count, configs.ToJsonNullIgnore());

            var configView = _webAppRepo.GetSitescopeConnectorConfig(configs.Last().Id);

            Assert.AreNotEqual(null, configView);
            Console.WriteLine(configView.ToJson());
        }

        [TestMethod]
        public async Task DeleteConnectorTest()
        {
            var config = new SitescopeConnectorConfigView();
            config.Server = "http://testfordelete";
            config.Username = "admin";
            config.Password = "admin";

            OperationStatus saved = _webAppRepo.SaveSitescopeConnectorConfig(config);

            Assert.AreEqual(true, saved.Status, saved.Message);
            var addConfig = saved.Data as SitescopeConnectorConfigView;
			Console.WriteLine("To Delete config: " + addConfig.ToJsonNullIgnore());
            var deleted = _webAppRepo.DeleteSitescopeConfig(addConfig);
            Assert.AreEqual(true, deleted.Status);

            Console.WriteLine(_webAppRepo.GetAllSitescopeConnectorConfigurations().ToJsonNullIgnore());
        }
    }
}
