// --------------------------------------------------------------------------------------------------------------------
// <copyright file="NagiosTstarTelTest.cs" company="">
//   
// </copyright>
// <summary>
//   Summary description for NagiosTstarTelTest
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace FsDashboard.RepositoryTests
{
    #region

    using System;
    using System.Linq;

    using Foreshow.Helper;

    using FsDashboard.Model;
    using FsDashboard.Repository;
    using FsDashboard.Repository.Helper;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    #endregion

    /// <summary>
    ///     Summary description for NagiosTstarTelTest
    /// </summary>
    [TestClass]
    public class NagiosTstarTelTests
    {
        /// <summary>
        /// The test context instance.
        /// </summary>
        private TestContext testContextInstance;

        /// <summary>
        ///     Gets or sets the test context which provides
        ///     information about and functionality for the current test run.
        /// </summary>
        public TestContext TestContext
        {
            get
            {
                return testContextInstance;
            }

            set
            {
                testContextInstance = value;
            }
        }

        #region Additional test attributes

        // You can use the following additional attributes as you write your tests:
        // Use ClassInitialize to run code before running the first test in the class
        // [ClassInitialize()]
        // public static void MyClassInitialize(TestContext testContext) { }
        // Use ClassCleanup to run code after all tests in a class have run
        // [ClassCleanup()]
        // public static void MyClassCleanup() { }
        // Use TestInitialize to run code before running each test 
        // [TestInitialize()]
        // public void MyTestInitialize() { }
        // Use TestCleanup to run code after each test has run
        // [TestCleanup()]
        // public void MyTestCleanup() { }
        #endregion

        /// <summary>
        /// The dashboard repo.
        /// </summary>
        private FsDashboardRepository dashboardRepo = new FsDashboardRepository(GetConfiguration);

        /// <summary>
        /// Gets the get configuration.
        /// </summary>
        public static DashboardConfiguration GetConfiguration
        {
            get
            {
                var config = new DashboardConfiguration();

                config.FsNagiosConfiguration = new FsNagiosConfiguration(
                    "localhost", 
                    3306, 
                    "nagios", 
                    "nagios", 
                    "nagios");
                return config;
            }
        }


        [TestMethod]
        [TestCategory("TStarTel.Performance")]
        public void PerformanceDataTest()
        {
            var filter = new FsDbPerformanceFilter()
            { Group = "XWS", MonitorName = "cpu" };
            TestPerfFilter(filter);

            filter = new FsDbPerformanceFilter() { Group = "XWS", MonitorName = "mem" };
            TestPerfFilter(filter);

            filter = new FsDbPerformanceFilter() { Group = "XWS", MonitorName = "disk" };
            TestPerfFilter(filter);


            filter = new FsDbPerformanceFilter() { Group = "estore", MonitorName = "cpu",HostAlias = "vma vmf"};
            TestPerfFilter(filter);

            filter = new FsDbPerformanceFilter() { Group = "estore", MonitorName = "mem", HostAlias = "vma vmf" };
            TestPerfFilter(filter);

            filter = new FsDbPerformanceFilter() { Group = "estore", MonitorName = "disk", HostAlias = "vma vmf" };
            TestPerfFilter(filter);


            filter = new FsDbPerformanceFilter() { Group = "ts", MonitorName = "cpu" };
            TestPerfFilter(filter);

            filter = new FsDbPerformanceFilter() { Group = "ts", MonitorName = "mem"};
            TestPerfFilter(filter);

            filter = new FsDbPerformanceFilter() { Group = "ts", MonitorName = "disk" };
            TestPerfFilter(filter);

            filter = new FsDbPerformanceFilter() { Group = "pos", MonitorName = "cpu" };
            TestPerfFilter(filter);

            filter = new FsDbPerformanceFilter() { Group = "pos", MonitorName = "mem" };
            TestPerfFilter(filter);

            filter = new FsDbPerformanceFilter() { Group = "pos", MonitorName = "disk" };
            TestPerfFilter(filter);

        }
        private void TestPerfFilter(FsDbPerformanceFilter filter)
        {
            var perfData = dashboardRepo.GetPerformanceViews(filter);
            //Assert.AreNotEqual(0, perfData.Count, filter.ToJson());
            Console.WriteLine(filter.Group +  " State: " + perfData.Count);

            foreach (var fsPerformanceView in perfData.Where(
                w => 
                    (
                    w.MonitorName.Contains("disk",StringComparison.OrdinalIgnoreCase)
                    && (
                            w.ObjectName.Contains("#0", StringComparison.OrdinalIgnoreCase) ||
                             w.ObjectName.Contains("#4", StringComparison.OrdinalIgnoreCase)) 
                    )
                    || (w.MonitorName.Contains("cpu", StringComparison.OrdinalIgnoreCase) 
                    &&(
                        w.ObjectName.Contains("idle", StringComparison.OrdinalIgnoreCase) ||
                        w.ObjectName.Contains("5_min_avg_Load#0", StringComparison.OrdinalIgnoreCase))
                    )
                    ||
                    (
                    w.MonitorName.Contains("mem", StringComparison.OrdinalIgnoreCase)
                    && (
                            w.ObjectName.Contains("#0", StringComparison.OrdinalIgnoreCase) ||
                             w.ObjectName.Contains("#4", StringComparison.OrdinalIgnoreCase))
                    )
                ))
            {
                Console.WriteLine("{0}|{1}|{2}|{3}|{4}|{5}",
                    fsPerformanceView.ObjectName,
                    fsPerformanceView.MeasureUnit.Amount,
                    fsPerformanceView.MeasureUnit.Unit,
                    fsPerformanceView.MonitorName,
                    fsPerformanceView.HostAlias,
                    fsPerformanceView.Description);
                
            }
            Console.WriteLine();

            Console.WriteLine();

        }

        /// <summary>
        /// The xws url test.
        /// </summary>
        [TestMethod]
        [TestCategory("TStarTel")]
        public void XwsUrlTest()
        {
            var filter = new FsDbHealthStateFilter { Group = "XWS", MonitorName = "URL" };
            TestHealthStateFilter(filter);
        }

        /// <summary>
        /// The pos fox url test.
        /// </summary>
        [TestMethod]
        [TestCategory("TStarTel")]
        public void PosFoxUrlTest()
        {
            var filter = new FsDbHealthStateFilter { Group = "pos", MonitorName = "URL" };
            TestHealthStateFilter(filter);
        }

        /// <summary>
        /// The ts url test.
        /// </summary>
        [TestMethod]
        [TestCategory("TStarTel")]
        public void TsUrlTest()
        {
            var filter = new FsDbHealthStateFilter { Group = "ts", MonitorName = "URL" };
            TestHealthStateFilter(filter);
        }

        /// <summary>
        /// The e store mainest.
        /// </summary>
        [TestMethod]
        [TestCategory("TStarTel")]
        public void eStoreMainest()
        {
            // HealthState/TopNStateView/Top[8][0].ModificationTimeDisplay?title=eStore╰参&servicename=url j&group=estore,HostAlias=VMA03 VMA02&replace=(vma025)=$1():(vma024)=$1():(vma021)=$1(玡):(vma022)=$1(玡):(vma03.)=$1(玡)
            /// 

            var filter = new FsDbHealthStateFilter { Group = "estore", HostAlias = "VMA03 VMA02", MonitorName = "url" };
            TestHealthStateFilter(filter);
        }

        /// <summary>
        /// The e store front url test.
        /// </summary>
        [TestMethod]
        [TestCategory("TStarTel")]
        public void eStoreFrontUrlTest()
        {
            // HealthState/TopNStateView/Top[8][0].ModificationTimeDisplay?title=eStore╰参&servicename=url j&group=estore,HostAlias=VMA03 VMA02&replace=(vma025)=$1():(vma024)=$1():(vma021)=$1(玡):(vma022)=$1(玡):(vma03.)=$1(玡)
            /// 

            var filter = new FsDbHealthStateFilter
                             {
                                 Group = "estore", 
                                 HostAlias = "VMA021 VMA022 VMA023 VMA033 VMA034 VMA035", 
                                 MonitorName = "url"
                             };
            TestHealthStateFilter(filter);
        }

        /// <summary>
        /// The e store backend url test.
        /// </summary>
        [TestMethod]
        [TestCategory("TStarTel")]
        public void eStoreBackendUrlTest()
        {
            var filter = new FsDbHealthStateFilter
                             {
                                 Group = "estore", 
                                 HostAlias = "VMA025 VMA024", 
                                 MonitorName = "URL"
                             };
            TestHealthStateFilter(filter);
        }

        /// <summary>
        /// The e store vmb cpu test.
        /// </summary>
        [TestMethod]
        [TestCategory("TStarTel")]
        public void eStoreVmbCpuTest()
        {
            var filter = new FsDbHealthStateFilter { Group = "estore", HostAlias = "vmb", MonitorName = "cpu" };
            TestHealthStateFilter(filter);
        }

        /// <summary>
        /// The test filter.
        /// </summary>
        /// <param name="filter">
        /// The filter.
        /// </param>
        private void TestHealthStateFilter(FsDbHealthStateFilter filter)
        {
            var allHealthState = dashboardRepo.GetAllFsDbHealthStateList;
            Assert.AreNotEqual(0, allHealthState.Count);
            Console.WriteLine("All State: " + allHealthState.Count);
            var filterState = allHealthState.Filter(filter);
            Assert.AreNotEqual(0, filterState.Count);
            Assert.AreNotEqual(allHealthState.Count, filterState.Count);
            Console.WriteLine("After Filter: " + filterState.Count);
            Console.WriteLine("====================");

            PrintHealthState(filterState);
        }

        /// <summary>
        /// The print health state.
        /// </summary>
        /// <param name="stateList">
        /// The state list.
        /// </param>
        private void PrintHealthState(FsDbHealthStateList stateList)
        {
            foreach (var healthState in stateList)
            {
                Console.WriteLine(healthState.RawData);
            }
        }
    }
}