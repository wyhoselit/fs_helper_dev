namespace FsWeb.Repository.Helpers.Nagios.Tests
{
    #region

    using System;

    using Foreshow.Helper;

    using FsWeb.Models;
    using FsWeb.Models.ViewModels;
    using FsWeb.Repository.Nagios.Helpers;

    using FSHelper.Nagios.Model;

    using global::FsDashboard.Model;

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

        //[TestMethod]
        //public void NagiosAutoMapperConfig_IsVaild()
        //{
        //    NagiosAutoMapperConfig.Mapper.ConfigurationProvider.AssertConfigurationIsValid();
        //}

        //[TestMethod]
        //public void NagiosEngineAutoMapperTest()
        //{
 
        //    var nagiosConnectorFromNagios =
        //        NagiosAutoMapperConfig.Mapper.Map<NagiosConfiguration, NagiosConnectorConfiguration>(
        //            _nagiosEngine.Configuration);
        //    Console.WriteLine("NagiosConfig to NagiosConnector");
        //    Console.WriteLine(nagiosConnectorFromNagios.ToJsonNullIgnore());
        //    Assert.AreEqual(_nagiosEngine.Configuration.Mysql.Server, nagiosConnectorFromNagios.MysqlServer);
        //    Assert.AreEqual(_nagiosEngine.Configuration.Mysql.Password, nagiosConnectorFromNagios.MysqlPassword.Decrypt());


        //    var nagiosFromConnector =
        //        NagiosAutoMapperConfig.Mapper.Map<NagiosConnectorConfiguration, NagiosConfiguration>(
        //            nagiosConnectorFromNagios);
        //    Console.WriteLine("NagiosConector to NagiosConfig");
        //    Console.WriteLine(nagiosFromConnector.ToJsonNullIgnore());
        //    Assert.AreEqual(_nagiosEngine.Configuration.Mysql.Server, nagiosFromConnector.Mysql.Server);
        //    Assert.AreEqual(_nagiosEngine.Configuration.Mysql.Password, nagiosFromConnector.Mysql.Password);

        //    var nagiosConnectorView =
        //        NagiosAutoMapperConfig.Mapper.Map<NagiosConnectorConfiguration, NagiosConnectorConfigView>(
        //            nagiosConnectorFromNagios);
        //    Console.WriteLine("NagiosConnector to NagiosView");
        //    Console.WriteLine(nagiosConnectorView.ToJsonNullIgnore());
        //    Assert.AreEqual(_nagiosEngine.Configuration.Mysql.Server, nagiosConnectorView.MysqlServer);
        //    Assert.AreEqual(_nagiosEngine.Configuration.Mysql.Password, nagiosConnectorView.MysqlPassword);


        //    var nagiosConnectorViewFromNagios =
        //        NagiosAutoMapperConfig.Mapper.Map<NagiosConfiguration, NagiosConnectorConfigView>(
        //            _nagiosEngine.Configuration);
        //    Console.WriteLine("NagiosConfig to NagiosView");
        //    Console.WriteLine(nagiosConnectorViewFromNagios.ToJsonNullIgnore());
        //    Assert.AreEqual(_nagiosEngine.Configuration.Mysql.Server, nagiosConnectorViewFromNagios.MysqlServer);
        //    Assert.AreEqual(_nagiosEngine.Configuration.Mysql.Password, nagiosConnectorViewFromNagios.MysqlPassword);



        //    var nagiosConnectorFromView =
        //        NagiosAutoMapperConfig.Mapper.Map<NagiosConnectorConfigView, NagiosConnectorConfiguration>(
        //            nagiosConnectorView);

        //    Console.WriteLine("NagiosConnectorView to NagiosConnector");
        //    Console.WriteLine(nagiosConnectorFromView.ToJsonNullIgnore());
        //    Assert.AreEqual(nagiosConnectorFromNagios.MysqlServer, nagiosConnectorFromView.MysqlServer);
        //    Assert.AreEqual(nagiosConnectorFromNagios.MysqlPassword.Decrypt(), nagiosConnectorView.MysqlPassword);



        //}
    }
}