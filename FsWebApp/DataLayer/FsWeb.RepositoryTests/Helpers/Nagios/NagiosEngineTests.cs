namespace FsWeb.Repository.Helpers.Nagios.Tests
{
    #region

    using System;

    using Foreshow.Helper;

    using FsWeb.Models;
    using FsWeb.Models.ViewModels;
    using FsWeb.Repository.Nagios.Helpers;

    using FSHelper.Nagios.Model;

    using global::FsDashboard.Repository.Models;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    #endregion

    [TestClass]
    public class NagiosEngineTests
    {
        private NagiosEngine _nagiosEngine;

        [TestInitialize]
        public void TestInit()
        {
            var nagiosConfig = new NagiosConfiguration(
                "127.0.0.1",
                mysqlDatabase: "nagios",
                port: 3306,
                username: "nagios",
                password: "nagios");

            _nagiosEngine = new NagiosEngine(nagiosConfig);
        }

        [TestMethod]
        public void GetAllNagiosHealthStateDataTest()
        {
            var stateData = _nagiosEngine.GetAllNagiosHealthStateData(new NagiosServiceStateFilter());
            Assert.AreNotEqual(0, stateData.Count);
            Console.WriteLine("Health State: " + stateData.Count);
        }

        [TestMethod]
        public void NagiosAutoMapperConfig_IsVaild()
        {
            NagiosAutoMapperConfig.Mapper.ConfigurationProvider.AssertConfigurationIsValid();
        }

        [TestMethod]
        public void NagiosEngineAutoMapperTest()
        {
            var fsnagios =
                NagiosAutoMapperConfig.Mapper.Map<NagiosConfiguration, FsNagiosConfiguration>(
                    _nagiosEngine.Configuration);
            Console.WriteLine(fsnagios.ToJsonNullIgnore());

            var nagiosConnector =
                NagiosAutoMapperConfig.Mapper.Map<FsNagiosConfiguration, NagiosConnectorConfiguration>(fsnagios);
            Console.WriteLine(nagiosConnector.ToJsonNullIgnore());

            var nagiosConnectorView =
                NagiosAutoMapperConfig.Mapper.Map<NagiosConnectorConfiguration, NagiosConnectorConfigView>(
                    nagiosConnector);
            Console.WriteLine(nagiosConnectorView.ToJsonNullIgnore());

            nagiosConnector =
                NagiosAutoMapperConfig.Mapper.Map<NagiosConnectorConfigView, NagiosConnectorConfiguration>(
                    nagiosConnectorView);
            Console.WriteLine(nagiosConnector.ToJsonNullIgnore());


            var nagiosFromFsNagios =
                NagiosAutoMapperConfig.Mapper.Map<FsNagiosConfiguration, NagiosConfiguration>(fsnagios);
            Console.WriteLine(nagiosFromFsNagios.ToJsonNullIgnore());

            var nagiosConnectorFromNagios =
                NagiosAutoMapperConfig.Mapper.Map<NagiosConfiguration, NagiosConnectorConfiguration>(
                    _nagiosEngine.Configuration);
            Console.WriteLine(nagiosConnectorFromNagios.ToJsonNullIgnore());

            var nagiosFromConnector =
                NagiosAutoMapperConfig.Mapper.Map<NagiosConnectorConfiguration, NagiosConfiguration>(
                    nagiosConnectorFromNagios);
            Console.WriteLine(nagiosFromConnector.ToJsonNullIgnore());
        }
    }
}