using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FsWeb.Repository.Helpers.Nagios;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace FsWeb.Repository.Helpers.Nagios.Tests
{
    using FsWeb.Models;
    using FSHelper.Nagios.Model;

    [TestClass()]
    public class NagiosEngineTests
    {
        [TestMethod()]
        public void GetAllNagiosHealthStateDataTest()
        {
            var nagiosConfig = new NagiosConfiguration(
                mysqlServer: "127.0.0.1",
                mysqlDatabase: "nagios",
                port: 3306,
                username: "nagios",
                password: "nagios");

            NagiosEngine nagiosEngine = new NagiosEngine(nagiosConfig);

            var stateData = nagiosEngine.GetAllNagiosHealthStateData(new NagiosServiceStateFilter());
            Assert.AreNotEqual(0, stateData.Count);
            Console.WriteLine("Health State: "+ stateData.Count);
        }
    }
}
