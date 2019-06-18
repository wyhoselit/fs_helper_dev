using FSHelper.Icinga.Repository;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Foreshow.Helper;
using FSHelper.Icinga.Model;
using FSHelper.Icinga.Model.Helper;
using FSHelper.Icinga.Repository.Helper;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UnitConversionLib;

// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IcingaRepositoryTests.cs" company="">
//   
// </copyright>
// <summary>
//   The icinga repository tests.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace FSHelper.Icinga.Repository.Tests
{
    #region



    #endregion

    /// <summary>
    ///     The Icinga repository tests.
    /// </summary>
    [TestClass]
    public class IcingaRepositoryTests
    {
        /// <summary>
        ///     Gets the get Icinga config.
        /// </summary>
        public IcingaConfiguration GetIcingaConfig
        {
            get { return new IcingaConfiguration("10.10.162.101", 3306, "icinga", "icinga", "icinga"); }
        }

        [TestMethod]
        public void CanConnectDataBaseTest()
        {
            IIcingaRepository icingaRepo = new IcingaRepository(GetIcingaConfig);
            var connectStatus = icingaRepo.DbConnectionStatus;
            Assert.AreNotEqual(false, connectStatus.Status, connectStatus.ToJson());
            Console.WriteLine("Return: " + connectStatus.ToJson());
        }

        [TestMethod]
        public void CheckDatabaseStatusTest()
        {
            IIcingaRepository icingaRepo = new IcingaRepository(GetIcingaConfig);
            var dbStatus = icingaRepo.GetDatabaseStatus;
            Assert.AreNotEqual(false, dbStatus.Status, dbStatus.ToJson());
            Console.WriteLine("Return: " + dbStatus.ToJson());
        }

        [TestMethod]
        public void GetPeformanceRawViewsFilterEmptyTest()
        {
            IIcingaRepository icingaRepo = new IcingaRepository(GetIcingaConfig);
            var filter = new IcingaServiceStateFilter
            {
                HostAlias = "a0-acunetix"
            };
            var perfRawViews = icingaRepo.GetPerformanceRawViews(filter);
            Console.WriteLine("# of data: " + perfRawViews.Count);
            Assert.AreNotEqual(0, perfRawViews.Count);

            foreach (var icingaServicePerformanceRawView in perfRawViews.Take(5))
            {
                Console.WriteLine(icingaServicePerformanceRawView);
            }
        }

        [TestMethod]
        public void GetPeformanceRawViewsTest()
        {
            var icingaRepo = new IcingaRepository(GetIcingaConfig);
            var perfRawViews = icingaRepo.GetPerformanceRawViews();
            Console.WriteLine("# of data: " + perfRawViews.Count);
            Assert.AreNotEqual(0, perfRawViews.Count);
        }

        [TestMethod]
        public void GetPerfValuesTest()
        {
            var icingaRepo = new IcingaRepository(GetIcingaConfig);
            var data = icingaRepo.GetAllPerformanceData.ToList();
            Console.WriteLine("# of data: " + data.Count);
            Assert.AreNotEqual(0, data.Count);

            foreach (var perfView in data.Take(100))
            {
                Console.WriteLine(perfView.PerfValues.ToJson());
            }
        }

        [TestMethod]
        public void GetToPerformanceRawViewsTest()
        {
            var icingaRepo = new IcingaRepository(GetIcingaConfig);

            var data = icingaRepo.GetAllPerformanceData.ToPerformanceRawViews();
            Console.WriteLine("# of data: " + data.Count);
            Assert.AreNotEqual(0, data.Count);

            foreach (var perfRawView in data.Where(w => w.PerfValue.Amount < 0).Take(1000))
            {
                Console.WriteLine(perfRawView);
            }
        }

        [TestMethod]
        public void MeasureMentLibTest()
        {
            //http://www.codeproject.com/Articles/787029/UnitConversionLib-Smart-Unit-Conversion-Library-in
            var D = Measurable.Parse("100m");
            var T = Measurable.Parse("10sec");
            var V = D / T;
            Console.WriteLine("{0:0.0}", V); // will show 10.0 m/sec

            var bit = Unit.CreateNew("b");
            var B = bit * 8;
            Unit.Register(ref B, "B");
            var KB = B * 1024;
            Unit.Register(ref KB, "KB");
            var MB = KB * 1024;
            Unit.Register(ref MB, "MB");
            var GB = MB * 1024;
            Unit.Register(ref GB, "GB");

            var G = Measurable.Parse("17GB");
            var M = G.ConvertTo(MB);
            Console.WriteLine("{0} = {1} ", G, M);
        }

        private void GetMeasureMent(string perfValue)
        {
            var D = Measurable.Parse("100m");
            var T = Measurable.Parse("10sec");
            var V = D / T;
            Console.WriteLine("{0:0.0}", V); // will show 10.0 m/sec

            var bit = Unit.CreateNew("b");
            var B = bit * 8;
            Unit.Register(ref B, "B");
            var KB = B * 1024;
            Unit.Register(ref KB, "KB");
            var MB = KB * 1024;
            Unit.Register(ref MB, "MB");
            var GB = MB * 1024;
            Unit.Register(ref GB, "GB");

            //http://www.codeproject.com/Articles/787029/UnitConversionLib-Smart-Unit-Conversion-Library-in
            var thisUnit = string.Empty;
            foreach (var s in perfValue.Split("|"))
            {
                if (s.IsEmpty() || s.Contains(":"))
                {
                    continue;
                }
                var pattern = @"([\d|\.]*)([\w|%|\/]*)";
                thisUnit = s.RegReplace(pattern, "$2");
                var unit = Unit.GetRegisteredUnit(thisUnit);

                Console.Write(s + "=");
                Measurable mp = s.Replace(thisUnit, " " + thisUnit);
                Console.WriteLine("{0} : {1}", mp.Amount, mp.Unit);
            }
        }

        [TestMethod]
        public void GetUnitSpecialTest()
        {
            //procs, 0|-w|-s|0|
            var v = "0|-w|-s|0|";

            GetUnit(v);
        }

        [TestMethod]
        public void PerfDataSpliteSpecialTest()
        {
            var query = string.Empty;
            query = @"cpu_num=1, mem_total=14336, disk_num=2, net_num=1;;;;;";
            Console.WriteLine(query);
            Console.WriteLine(query.PerfDataToQueryString());

            query = @"6TO4_Adapter_0_Netflow_In=0Bps;;;;6TO4_Adapter_0_Netflow_Out=0Bps;;;;";
            Console.WriteLine(query);
            Console.WriteLine(query.PerfDataToQueryString());

            query =
                "time=0.01  'dlr'=0;50;100;0;100 'ota'=1;50;100;0;100 'ota_archive'=0;50;100;0;100 'ota_clear'=0;50;100;0;100 'postgres'=1;50;100;0;100 'template0'=0;50;100;0;100 'template1'=0;50;100;0;100";
            Assert.AreEqual(
                "time=0.01&dlr=0|50|100|0|100&ota=1|50|100|0|100&ota_archive=0|50|100|0|100&ota_clear=0|50|100|0|100&postgres=1|50|100|0|100&template0=0|50|100|0|100&template1=0|50|100|0|100",
                query.PerfDataToQueryString());


            query = "query_duration=0.001389s;50;200 'computed'=51;100;200";
            Assert.AreEqual("query_duration=0.001389s|50|200&computed=51|100|200", query.PerfDataToQueryString());
            Console.WriteLine(query);
            query = @"'E:\ Used Space'=0.61Gb;28.37;33.69;0.00;35.47";
            Assert.AreEqual(@"E:\_Used_Space=0.61Gb|28.37|33.69|0.00|35.47", query.PerfDataToQueryString());
            Console.WriteLine(query);

            query = @"'5 min avg Load'=3%;80;90;0;100";
            Assert.AreEqual("5_min_avg_Load=3%|80|90|0|100", query.PerfDataToQueryString());
            Console.WriteLine(query);
        }

        private void GetUnit(string perfValue)
        {
            Console.WriteLine(perfValue);
            var unit = string.Empty;
            foreach (var s in perfValue.Split("|"))
            {
                if (s.IsEmpty() || s.Contains(":"))
                {
                    continue;
                }
                Console.Write(s + "=");
                //var pattern = @"([\d|\.]*)([\w|%|\/]*)";
                var pattern = @"^(([\.|\d]+\.?\d*)([Ee][+-]?(\d+))?)\s?(.*?)$";
                var mt = s.RegMatch(pattern);
                var n = mt.Groups[1].Value;
                unit = (mt.Groups[5].Value).Length > 0 ? mt.Groups[5].Value : unit;

                if (!n.Match(@"\d+")) continue;

                var number = n.TryGetDouble();
                Assert.AreNotEqual(double.MinValue, number, n);

                Console.Write(number + "(" + n + ")");
                Console.WriteLine(" :" + unit);
            }
        }

        [TestMethod]
        public void PerfDataToDictionaryTest()
        {
            var icingaRepo = new IcingaRepository(GetIcingaConfig);
            var data = icingaRepo.GetAllPerformanceData.Where(w => !w.ServicePerfData.Equals("")).ToList();
            Console.WriteLine("# of data: " + data.Count);
            Assert.AreNotEqual(0, data.Count);

            foreach (var icingaServiceStateView in data)
            {
                Console.WriteLine(icingaServiceStateView.ServicePerfData);
                Console.WriteLine(icingaServiceStateView.ServicePerfData.PerfDataToQueryString());
                var perfDic = icingaServiceStateView.ServicePerfData.PerfDataToDictionary();

                foreach (var perfKey in perfDic)
                {
                    Console.WriteLine(perfKey);
                    GetUnit(perfKey.Value);
                    //GetMeasureMent(perfKey.Value);
                }
                //Console.WriteLine(
                //    "".Add(
                //        icingaServiceStateView.ServicePerfData,
                //        perfDic.ToJson(),
                //        "=========="));
            }
        }

        /// <summary>
        ///     The perf data to query string test.
        /// </summary>
        [TestMethod]
        public void PerfDataToQueryStringTest()
        {
            var icingaRepo = new IcingaRepository(GetIcingaConfig);
            var data = icingaRepo.GetAllPerformanceData.Where(w => !w.ServicePerfData.Equals("")).ToList();
            Console.WriteLine("# of data: " + data.Count);
            Assert.AreNotEqual(0, data.Count);

            foreach (var icingaServiceStateView in data)
            {
                Console.WriteLine(
                    "".Add(
                        icingaServiceStateView.ServicePerfData,
                        icingaServiceStateView.ServicePerfData.PerfDataToQueryString(),
                        "=========="));
            }
        }

        /// <summary>
        ///     The get service data test.
        /// </summary>
        [TestMethod]
        public void GetServiceDataTest()
        {
            var icingaRepo = new IcingaRepository(GetIcingaConfig);
            var data = icingaRepo.GetAllServiceData;
            Console.WriteLine("# of data: " + data.Count);
            Assert.AreNotEqual(0, data.Count);

            foreach (var icingaServiceStateView in data.Take(10))
            {
                Console.WriteLine(icingaServiceStateView);
            }
        }

        [TestMethod]
        public void GetServiceGroupDataTest()
        {
            var icingaRepo = new IcingaRepository(GetIcingaConfig);
            var data = icingaRepo.GetAllServiceData;
            Console.WriteLine("# of data: " + data.Count);
            Assert.AreNotEqual(0, data
                .Where(w => w.ServiceGroup != "")
                .ToList().Count);

            foreach (var icingaServiceStateView in data
                .Where(w => w.ServiceGroup != "")
                .Take(10))
            {
                Console.WriteLine(icingaServiceStateView);
            }
        }

        [TestMethod]
        public void GetServiceDataChangeConfigFireTest()
        {
            var icingaRepo = new IcingaRepository(GetIcingaConfig);
            icingaRepo.IcingaConfiguration.CacheFolder = Path.GetTempPath();
            var data = icingaRepo.GetAllServiceData;
            Console.WriteLine("# of data: " + data.Count);
            Assert.AreNotEqual(0, data.Count);

            foreach (var icingaServiceStateView in data.Take(10))
            {
                Console.WriteLine(icingaServiceStateView);
            }
        }

        /// <summary>
        ///     The icinga service state filter test.
        /// </summary>
        [TestMethod]
        public void icingaServiceStateFilterTest()
        {
            var icingaRepo = new IcingaRepository(GetIcingaConfig);
            var serviceAll = icingaRepo.GetAllServiceData;

            // foreach (var icingaServiceStateView in serviceAll.Take(10))
            // {
            // Console.WriteLine(IcingaServiceStateView);
            // }
            Assert.AreNotEqual(0, serviceAll.Count);
            var hostFilter = serviceAll.First().HostAlias;

            var filter = new IcingaServiceStateFilter { HostAlias = hostFilter };
            var filterHost = serviceAll.Filter(filter);

            Assert.AreNotEqual(serviceAll.Count, filterHost.Count);

            foreach (var icingaServiceStateView in filterHost.Take(10))
            {
                Console.WriteLine(icingaServiceStateView);
            }
        }

        [TestMethod()]
        public void GetPerformanceRawViewsFilterFromFileTest()
        {
            var filtered = new List<IcingaServiceStateFilter>();
            var filter = new IcingaServiceStateFilter();
            filter.HostAlias = "test";
            filtered.Add(filter);
            filter.HostAlias = "test2";
            filtered.Add(filter);

            filtered.WriteJsonFile("defaultPerf.json");

            var defaultFilter = "defaultPerf.json".ReadJsonFile<List<IcingaServiceStateFilter>>();

            Assert.AreNotEqual(0, defaultFilter.Count);

            defaultFilter.ForEach(p => Console.WriteLine(p.ToJson()));

        }
    }
}