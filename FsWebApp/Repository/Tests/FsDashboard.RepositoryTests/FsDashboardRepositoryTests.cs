// --------------------------------------------------------------------------------------------------------------------
// <copyright file="FsDashboardRepositoryTests.cs" company="">
//   
// </copyright>
// <summary>
//   The fs dashboard repository tests.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

 // --------------------------------------------------------------------------------------------------------------------
// <copyright file="FsDashboardRepositoryTests.cs" company="">
// </copyright>
// <summary>
//   The fs dashboard repository tests.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace FsDashboard.Repository.Tests
{
    #region

    using System;
    using System.Linq;
    using System.Reflection;
    using System.Text.RegularExpressions;

    using Foreshow.Helper;
    using Foreshow.Helper.Model;

    using FsDashboard.Model;
    using FsDashboard.Repository.Helper;

    using FSHelper.Nagios.Model;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    #endregion

    /// <summary>
    ///     The fs dashboard repository tests.
    /// </summary>
    [TestClass]
    public class FsDashboardRepositoryTests
    {
        /// <summary>
        ///     The dashboard repo.
        /// </summary>
        private FsDashboardRepository dashboardRepo = new FsDashboardRepository(GetConfiguration);

        [TestMethod]
        public void GetEnumValueTest()
        {
            foreach (var val in FsHelper.EnumGetValues<AlertState>())
            {
                Console.WriteLine(val);
            }
        }
        /// <summary>
        ///     The get property test.
        /// </summary>
        [TestMethod]
        public void GetPropertyTest()
        {
            PrintProperty(new FsPerformanceView().GetProperties());
            PrintProperty(new TopNAnalysisView().GetProperties());
        }

        /// <summary>
        /// The print property.
        /// </summary>
        /// <param name="properties">
        /// The properties.
        /// </param>
        private void PrintProperty(PropertyInfo[] properties)
        {
            foreach (var property in properties)
            {
                var typeCode = Type.GetTypeCode(property.PropertyType);

                // CommonDataType statusType = (CommonDataType)Enum.Parse(typeof(CommonDataType), typeCode.ToString());
                Console.WriteLine("{0}: {1}({2})", property.Name, property.PropertyType, typeCode);
            }

            Console.WriteLine("==========================");
        }

        /// <summary>
        ///     Gets the get configuration.
        /// </summary>
        public static DashboardConfiguration GetConfiguration
        {
            get
            {
                var config = new DashboardConfiguration();

                //config.FsNagiosConfiguration = new FsNagiosConfiguration("localhost", 3306, "nagios", "nagios", "nagios");
                config.FsScomConfiguration = new FsScomConfiguration(".", "OperationsManagerTrend");
                
                return config;
            }
        }

        /// <summary>
        /// The health state group test.
        /// </summary>
        [TestMethod]
        public void HealthStateGroupTest()
        {
            var filter = new FsDbHealthStateFilter { Group = "Pos", MonitorName = "URL" };
            var allHealthState = dashboardRepo.GetAllFsDbHealthStateList;
            var pos = allHealthState.Filter(filter);

            Assert.AreNotEqual(0, pos.Count);

            // PrintHealthState(pos);
            var groupByResult =
                pos.ToFsHealthStateViews(dashboardRepo.Configuration)
                    .GroupBy(g => new { g.HostAlias })
                    .Select(
                        g =>
                        new FsGroupByView()
                            {
                                GroupByName = g.Key.HostAlias, 
                                AlertState = (int) g.Min(m => m.AlertState), 
                                ModificationTime = g.Max(m => m.ModificationTime), 
                                HealthStateView = g.OrderBy(o => o.ServiceName).ToList()
                            });

            Console.WriteLine(groupByResult.ToJson(JsonFormatting.Indented));
        }

        /// <summary>
        ///     The get all fs db performance list test.
        /// </summary>
        [TestMethod]
        public void GetAllFsDbPerformanceListTest()
        {
            dashboardRepo.Configuration.FsNagiosConfiguration.DefaultPerformanceFilter = new NagiosServiceStateFilter
                                                                                             {
                                                                                                 ServiceDisplayName = "cpu mem disk"
                                                                                             };
            dashboardRepo.Configuration.SaveConfig();
            var allPerfList = dashboardRepo.GetAllFsDbPerformanceList;
            Assert.AreNotEqual(0, allPerfList.Count);
            Console.WriteLine("# of Performance: " + allPerfList.Count);
        }

        /// <summary>
        ///     The get all fs db performance list filter test.
        /// </summary>
        [TestMethod]
        public void GetAllFsDbPerformanceListFilterTest()
        {
            var allPerfData = dashboardRepo.GetAllFsDbPerformanceList;
            Assert.AreNotEqual(0, allPerfData.Count);
            Console.WriteLine("All Performance: " + allPerfData.Count);
            
            var filter = new FsDbPerformanceFilter{ Group = allPerfData.First(w => !w.Group.IsEmpty()).Group };
            var filterState = allPerfData.Filter(filter);
            Assert.AreNotEqual(0, filterState.Count);
            Assert.AreNotEqual(allPerfData.Count, filterState.Count);
            Console.WriteLine("After Filter: " + filterState.Count);
            Console.WriteLine("====================");

          
        }

        [TestMethod]
        public void GetAllFsDbPerformanceListIOPSTest()
        {
            var allPerfData = dashboardRepo.GetAllFsDbPerformanceList;
            Assert.AreNotEqual(0, allPerfData.Count);
            Console.WriteLine("All Performance: " + allPerfData.Count);

            var iposFilter = new FsDbPerformanceFilter()
            {
                ObjectName = @"Processor.*\% Processor Time"+ 
                                        "|Memory.*Available Mbytes"+
                                        "|Logical Disk.*Avg Disk Bytes" +
                                        "|Logical Disk.*Avg Disk Sec" +
                                        "|Logical Disk.*Current Disk Queue" +
                                        "|Logical Disk.*/Sec",

                SplitBy = "|"

            };
            //
            //var filter = new FsDbPerformanceFilter { Group = allPerfData.First(w => !w.Group.IsEmpty()).Group };
            var filterPerf= allPerfData.Filter(iposFilter);
            Assert.AreNotEqual(0, filterPerf.Count);
            //Assert.AreNotEqual(allPerfData.Count, filterPerf.Count);
            Console.WriteLine("After Filter: " + filterPerf.Count);
            Console.WriteLine("====================");

            foreach (var perfList   in filterPerf)
            {
                //Console.WriteLine(perfList.HostPath +" "+ perfList.ObjectName);
                Console.WriteLine(perfList.ToJsonNullIgnore());
            }
        }

        /// <summary>
        ///     The fs dashboard repository test.
        /// </summary>
        [TestMethod]
        [Ignore]
        public void FsDashboardRepositoryTest()
        {
            Assert.Fail();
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