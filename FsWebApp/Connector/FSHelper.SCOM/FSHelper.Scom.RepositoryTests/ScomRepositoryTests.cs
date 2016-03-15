using FSHelper.Scom.Repository;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FSHelper.Scom.Repository.Tests
{
    #region

    using System;
    using System.Configuration;
    using System.Linq;
    using System.Threading.Tasks;

    using Foreshow.Helper.Repository.Model;

    using FSHelper.Scom.Model;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    #endregion

    [TestClass]
    public class ScomRepositoryTests
    {
        public static ScomConfiguration GetScomConfiguration
        {
            get
            {
                var dbSetting = new DbSetting()
                                    {
                                        DataSource = ".", 
                                        Database = "OperationsManagerTrend",
                                        IntegratedSecuity = true
                                    };
                dbSetting = new DbSetting()
                {
                    DataSource = ".",
                    Database = "OperationsManagerTrend",
                    IntegratedSecuity = false,
                    UserName = "dashboard",
                    Password = "dashboard"
                };
                dbSetting = new DbSetting()
                {
                    DataSource = ".",
                    Database = "OperationsManagerTPOM",
                    IntegratedSecuity = false,
                    UserName = "dashboard",
                    Password = "dashboard"
                };
                
                //dbSetting = new DbSetting()
                //{
                //    DataSource = "10.2.0.15",
                //    Database = "OperationsManager",
                //    IntegratedSecuity = false,
                //    UserName = "slowhand",
                //    Password = "1qaz@WSX"
                //};
                return new ScomConfiguration(dbSetting);
            }
        }




        [TestMethod]
        public void GetAllPerformanceDataViewsTest()
        {
            IScomRepository scomRepo = new ScomRepository(GetScomConfiguration);
            var allperf = scomRepo.GetPerformanceDataViews();
            Assert.AreNotEqual(0, allperf.Count);
            Console.WriteLine("All Perf Data: " + allperf.Count);

            foreach (var scomPerformanceDataView in allperf.Take(10))
            {
                Console.Write(scomPerformanceDataView);
            }
        }

        [TestMethod()]
        public void GetAllPerformanceDataViewsFrom2007DbTest()
        {
            ScomRepository scomRepo = new ScomRepository(GetScomConfiguration);
            scomRepo.GetAllPerformanceDataViewsFrom2007Db();



        }

        [TestMethod()]
        public  async Task  GetAllPerformanceDataViewsFromDbAsyncTest()
        {
            ScomRepository scomRepo = new ScomRepository(GetScomConfiguration);

            var asyncResult = scomRepo.GetAllPerformanceDataViewsFromDbAsync();
            Console.WriteLine("Other");
            Console.WriteLine("Other");
            Console.WriteLine("Other");

            Console.WriteLine(asyncResult.Result.Count);

        }
    }
}