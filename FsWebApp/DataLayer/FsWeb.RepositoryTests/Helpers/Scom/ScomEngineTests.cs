namespace FsWeb.RepositoryTests.Helpers.Scom
{
    #region

    using System;
    using System.Threading.Tasks;

    using Foreshow.Helper;

    using FsWeb.Models;
    using FsWeb.Models.ViewModels;
    using FsWeb.Repository.Scom.Helpers;

    using FSHelper.Scom.Model;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    #endregion

    /// <summary>
    ///     Summary description for ScomEngineTests
    /// </summary>
    [TestClass]
    public class ScomEngineTests
    {
        [TestMethod]
        public void ScomAutoMapper_IsValidsTests()
        {
            ScomAutoMapperConfig.Mapper.ConfigurationProvider.AssertConfigurationIsValid();
        }

        [TestMethod]
        public async Task ScomAutoMapperTest()
        {
            var scomView = new ScomConnectorConfigView
                               {
                                   ScomDbDataSource = "ScomDatasource",
                                   ScomDbDatabase = "ScomDatabase",
                                   ScomDbIntegratedSerurity = true,
                                   ScomDbUsername = "ScomUsername",
                                   ScomDbPassword = "Scompassword"
                               };

            Console.WriteLine("scomConnector:" + scomView.ToJsonNullIgnore());

            var scomConnector =
                ScomAutoMapperConfig.Mapper.Map<ScomConnectorConfigView, ScomConnectorConfiguration>(scomView);
            Console.WriteLine("scomConnector: ".Add(scomConnector.ToJsonNullIgnore()));

            Assert.AreEqual(scomView.ScomDbDataSource, scomConnector.ScomDbDataSource);
            Assert.AreEqual(
                scomView.ScomDbPassword,
                scomConnector.ScomDbPassword.Decrypt(scomConnector.ScomDbDataSource));

            var scomConfigFromConnector =
                ScomAutoMapperConfig.Mapper.Map<ScomConnectorConfiguration, ScomConfiguration>(scomConnector);
            Console.WriteLine("ScomConfig: ".Add(scomConfigFromConnector.ToJsonNullIgnore()));

            Assert.AreEqual(scomConnector.ScomDbDataSource, scomConfigFromConnector.ScomDb.DataSource);
            Assert.AreEqual(
                scomConnector.ScomDbPassword,
                scomConfigFromConnector.ScomDb.Password.Encrypt(scomConfigFromConnector.ScomDb.DataSource));

            var scomConnectorFromConfig =
                ScomAutoMapperConfig.Mapper.Map<ScomConfiguration, ScomConnectorConfiguration>(scomConfigFromConnector);
            Console.WriteLine("ScomConnector: ".Add(scomConnectorFromConfig.ToJsonNullIgnore()));

            Assert.AreEqual(scomConnectorFromConfig.ScomDbDataSource, scomConnector.ScomDbDataSource);
            Assert.AreEqual(scomConnectorFromConfig.ScomDbPassword, scomConnector.ScomDbPassword);

            var scomConfigFromConnectorView =
                ScomAutoMapperConfig.Mapper.Map<ScomConnectorConfigView, ScomConfiguration>(scomView);
            Console.WriteLine("ScomConfig: ".Add(scomConfigFromConnectorView.ToJsonNullIgnore()));

            Assert.AreEqual(scomView.ScomDbDataSource, scomConfigFromConnectorView.ScomDb.DataSource);
            Assert.AreEqual(scomView.ScomDbPassword, scomConfigFromConnectorView.ScomDb.Password);

            var scomConnectorViewFromConfig =
                ScomAutoMapperConfig.Mapper.Map<ScomConfiguration, ScomConnectorConfigView>(scomConfigFromConnectorView);
            Console.WriteLine("scomConnectorViewFromConfig: ".Add(scomConnectorViewFromConfig.ToJsonNullIgnore()));

            Assert.AreEqual(scomView.ScomDbDataSource, scomConnectorViewFromConfig.ScomDbDataSource);
            Assert.AreEqual(scomView.ScomDbPassword, scomConnectorViewFromConfig.ScomDbPassword);
        }
    }
}