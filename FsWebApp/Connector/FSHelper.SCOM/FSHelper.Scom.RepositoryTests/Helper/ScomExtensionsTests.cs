namespace FSHelper.Scom.Repository.Tests.Helper
{
    #region

    using System;
    using System.Linq;

    using Foreshow.Helper.Repository.Model;

    using FSHelper.Scom.Model;
    using FSHelper.Scom.Repository.Performance;

    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using Foreshow.Helper.Model.DB;

    #endregion

    [TestClass]
    public class ScomExtensionsTests
    {
        public static ScomConfiguration GetScomConfiguration
        {
            get
            {
                var dbSetting = new DBSetting
                                    {
                                        DataSource = ".",
                                        Database = "OperationsManagerTrend",
                                        IntegratedSecuity = true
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
        public void GetAllPerformanceDataFilterTest()
        {
            var scomRepo = new ScomRepository(GetScomConfiguration);
            var allperf = scomRepo.GetAllPerformanceDataViewsFromDb();
            Assert.AreNotEqual(0, allperf.Count);
            Console.WriteLine("All Perf Data: " + allperf.Count);
            var filter = new ScomPerformanceDataFilter { ObjectName = "Processor" };

            var perfFilter = allperf.Filter(filter);

            Assert.AreNotEqual(0, perfFilter.Count);
            Assert.AreNotEqual(perfFilter.Count, allperf, "Filter return " + perfFilter.Count);
            Console.WriteLine("Perf Filter: " + perfFilter.Count);

            foreach (var scomPerformanceDataView in perfFilter.Take(10))
            {
                Console.Write(scomPerformanceDataView);
            }
        }

        [TestMethod]
        public void GetAllPerformanceDataExceptTest()
        {
            var scomRepo = new ScomRepository(GetScomConfiguration);
            var allperf = scomRepo.GetAllPerformanceDataViewsFromDb();
            Assert.AreNotEqual(0, allperf.Count);
            Console.WriteLine("All Perf Data: " + allperf.Count);
            var filter = new ScomPerformanceDataFilter
                             {
                                 ObjectName = "Processor|Memory|Disk",
                                 GroupDisplayNames = "Unix"
                             };

            var perfFilter = allperf.Filter(filter);

            Assert.AreNotEqual(0, perfFilter.Count);
            Assert.AreNotEqual(perfFilter.Count, allperf.Count, "Filter return " + perfFilter.Count);
            Console.WriteLine("Perf Filter: " + perfFilter.Count);

            //foreach (var scomPerformanceDataView in perfFilter.Take(10))
            //{
            //    Console.Write(scomPerformanceDataView);
            //}
            var except = new ScomPerformanceDataFilter
                             {
                                 CounterName =
                                     "% Interrupt Time|% DPC Time|% IO Wait Time|% Nice Time|% Idle Time|% User Time"
                             };

            var perfExcept = perfFilter.Except(except);
            Assert.AreNotEqual(0, perfExcept.Count);
            //Assert.AreNotEqual(perfFilter.Count, perfExcept.Count, "Except return " + perfExcept.Count);
            Console.WriteLine("perfExcept: " + perfExcept.Count);

            foreach (var scomPerformanceDataView in perfExcept.Take(10))
            {
                Console.Write(scomPerformanceDataView);
            }
        }
    }
}