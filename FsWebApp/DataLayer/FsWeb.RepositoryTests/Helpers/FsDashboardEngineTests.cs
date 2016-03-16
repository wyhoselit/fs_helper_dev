using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FsWeb.Repository.Helpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace FsWeb.Repository.Helpers.Tests
{
    using FSHelper.Nagios.Model;

    using global::FsDashboard.Model;

    [TestClass()]
    public class FsDashboardEngineTests
    {
        [TestMethod()]
        public void FsDbHealthStateFilterTest()
        {
            //var nagiosConfig = new FsNagiosConfiguration(
            //    server: "127.0.0.1",
            //    database: "nagios",
            //    port: 3306,
            //    username: "nagios",
            //    password: "nagios");

            //var dashboardConfig = new DashboardConfiguration
            //                          {
            //                              FsNagiosConfiguration = nagiosConfig
            //                          };
            //var dbEngine = new FsDashboardEngine(dashboardConfig);
            //var stateData =  dbEngine.GetAllFsDbHealthStateList;
            //Assert.AreNotEqual(0, stateData.Count);

            //Console.WriteLine("State Data Count: " + stateData.Count);

        
        }

        [TestMethod()]
        public void GetFsDbPerformanceFromAsyncTest()
        {
            Assert.Fail();
        }

    }
}
