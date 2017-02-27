using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper;
using FsWeb.Repository.FsDashboard.Performance;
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

        [TestMethod()]
        public void GetFsDbPerformanceUpdateAsyncTest()
        {
            //var fsdbEngine = new FsDashboardEngine();

            //Console.WriteLine("this.GetType().FullName: " + this.GetType().FullName);

            //TestType();

            ////var f = fsdbEngine.GetFsDbPerformanceUpdateAsync();

            ////Console.WriteLine( fsdbEngine.GetFsDbPerformanceUpdateAsync().GetType().FullName);

            //Console.WriteLine("TestType: " +TestType().GetType().FullName);

          

        }

        public FsDbPerformanceList TestType()
        {
            Console.WriteLine("Inside TestType: " + this.GetType().FullName);
            return new FsDbPerformanceList();
        }

        

    }
}
