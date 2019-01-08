using Microsoft.VisualStudio.TestTools.UnitTesting;
using FSHelper.Icinga.Repository;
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

    using System;
    using System.Data.Entity.Core.Metadata.Edm;
    using System.IO;
    using System.Linq;
    using System.Text.RegularExpressions;
    using System.Threading.Tasks;

    using Foreshow.Helper;
    using Foreshow.Helper.Model;

    using FSHelper.Icinga.Model;
    using FSHelper.Icinga.Repository.Helper;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    using UnitConversionLib;

    #endregion

    /// <summary>
    /// The Icinga repository tests.
    /// </summary>
    [TestClass]
    public class IcingaRepositoryTests
    {
        /// <summary>
        /// Gets the get Icinga config.
        /// </summary>
        public IcingaConfiguration GetIcingaConfig
        {
            get
            {
                return new IcingaConfiguration("10.2.10.60", 3306, "icinga", "icinga", "oopp890-");
            }
        }

        [TestMethod]
        public void CanConnectDataBaseTest()
        {
            IIcingaRepository icingaRepo = new IcingaRepository(GetIcingaConfig);
            OperationStatus connectStatus = icingaRepo.DbConnectionStatus;
            Assert.AreNotEqual(false, connectStatus.Status, connectStatus.ToJson());
            Console.WriteLine("Return: " + connectStatus.ToJson());
        }

        [TestMethod]
        public void CheckDatabaseStatusTest()
        {
            IIcingaRepository icingaRepo = new IcingaRepository(GetIcingaConfig);
            OperationStatus dbStatus = icingaRepo.GetDatabaseStatus;
            Assert.AreNotEqual(false, dbStatus.Status, dbStatus.ToJson());
            Console.WriteLine("Return: " + dbStatus.ToJson());
        }

        [TestMethod]
        public void GetPeformanceRawViewsFilterTest()
        {
            IIcingaRepository icingaRepo = new IcingaRepository(GetIcingaConfig);
            var filter = new IcingaServiceStateFilter
            {
                ServiceDisplayName = "cpu memory disk"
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
                Console.WriteLine(perfView.IcingaPerfValues.ToJson());
            }
        }

        [TestMethod]
        public void GetToPerformanceRawViewsTest()
        {
            var icingaRepo = new IcingaRepository(GetIcingaConfig);
            var data = icingaRepo.GetAllPerformanceData.ToPerformanceRawViews();
            Console.WriteLine("# of data: " + data.Count);
            Assert.AreNotEqual(0, data.Count);

            foreach (var perfRawView in data.Take(1000))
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

            Unit bit = Unit.CreateNew("b");
            Unit B = bit * 8;
            Unit.Register(ref B, "B");
            Unit KB = B * 1024;
            Unit.Register(ref KB, "KB");
            Unit MB = KB * 1024;
            Unit.Register(ref MB, "MB");
            Unit GB = MB * 1024;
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

            Unit bit = Unit.CreateNew("b");
            Unit B = bit * 8;
            Unit.Register(ref B, "B");
            Unit KB = B * 1024;
            Unit.Register(ref KB, "KB");
            Unit MB = KB * 1024;
            Unit.Register(ref MB, "MB");
            Unit GB = MB * 1024;
            Unit.Register(ref GB, "GB");

            //http://www.codeproject.com/Articles/787029/UnitConversionLib-Smart-Unit-Conversion-Library-in
            var thisUnit = String.Empty;
            foreach (var s in perfValue.Split("|"))
            {
                if (s.IsEmpty() || s.Contains(":"))
                {
                    continue;
                }
                var pattern = @"([\d|\.]*)([\w|%|\/]*)";
                thisUnit = s.RegReplace(pattern, "$2");
                Unit unit = Unit.GetRegisteredUnit(thisUnit);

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
            var query = String.Empty;

            query =
                "time=0.01  'dlr'=0;50;100;0;100 'ota'=1;50;100;0;100 'ota_archive'=0;50;100;0;100 'ota_clear'=0;50;100;0;100 'postgres'=1;50;100;0;100 'template0'=0;50;100;0;100 'template1'=0;50;100;0;100";
            Assert.AreEqual("time=0.01&dlr=0|50|100|0|100&ota=1|50|100|0|100&ota_archive=0|50|100|0|100&ota_clear=0|50|100|0|100&postgres=1|50|100|0|100&template0=0|50|100|0|100&template1=0|50|100|0|100", query.PerfDataToQueryString());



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
            var unit = String.Empty;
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

                double number = n.TryGetDouble();
                Assert.AreNotEqual(Double.MinValue, number, n);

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
        /// The perf data to query string test.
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
        /// The get service data test.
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
        /// The icinga service state filter test.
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

        /// <summary>
        /// The xws url test.
        /// </summary>
        [TestMethod]
        [TestCategory("TStarTel")]
        public void XwsUrlTest()
        {
            var icingaRepo = new IcingaRepository(GetIcingaConfig);
            var serviceAll = icingaRepo.GetAllServiceData;

            // foreach (var icingaServiceStateView in serviceAll.Take(10))
            // {
            // Console.WriteLine(icingaServiceStateView);
            // }
            Assert.AreNotEqual(0, serviceAll.Count);

            var filter = new IcingaServiceStateFilter { HostGroup = "XWS", ServiceDisplayName = "URL" };
            var filterHost = serviceAll.Filter(filter);

            Assert.AreNotEqual(serviceAll.Count, filterHost.Count);

            Console.WriteLine(" Number in the Group: #" + filterHost.Count);
            Console.WriteLine("=======================");
            foreach (var icingaServiceStateView in filterHost.Take(10))
            {
                Console.WriteLine(icingaServiceStateView);
            }

            Console.WriteLine("=======================");
            Console.WriteLine("Filter : " + filter);
        }

        /// <summary>
        /// The post fox url test.
        /// </summary>
        [TestMethod]
        [TestCategory("TStarTel")]
        public void PostFoxUrlTest()
        {
            var icingaRepo = new IcingaRepository(GetIcingaConfig);
            var serviceAll = icingaRepo.GetAllServiceData;

            // foreach (var icingaServiceStateView in serviceAll.Take(10))
            // {
            // Console.WriteLine(icingaServiceStateView);
            // }
            Assert.AreNotEqual(0, serviceAll.Count);

            var filter = new IcingaServiceStateFilter { HostGroup = "POS", ServiceDisplayName = "URL" };
            var filterHost = serviceAll.Filter(filter);

            Assert.AreNotEqual(serviceAll.Count, filterHost.Count);

            Console.WriteLine(" Number in the Group: #" + filterHost.Count);
            Console.WriteLine("=======================");
            foreach (var icingaServiceStateView in filterHost.Take(10))
            {
                Console.WriteLine(icingaServiceStateView);
            }

            Console.WriteLine("=======================");
            Console.WriteLine("Filter : " + filter);
        }

        /// <summary>
        /// The ts url test.
        /// </summary>
        [TestMethod]
        [TestCategory("TStarTel")]
        public void TsUrlTest()
        {
            var icingaRepo = new IcingaRepository(GetIcingaConfig);
            var serviceAll = icingaRepo.GetAllServiceData;

            // foreach (var icingaServiceStateView in serviceAll.Take(10))
            // {
            // Console.WriteLine(icingaServiceStateView);
            // }
            Assert.AreNotEqual(0, serviceAll.Count);

            var filter = new IcingaServiceStateFilter { HostGroup = "TS", ServiceDisplayName = "URL" };
            var filterHost = serviceAll.Filter(filter);

            Assert.AreNotEqual(serviceAll.Count, filterHost.Count);

            Console.WriteLine(" Number in the Group: #" + filterHost.Count);
            Console.WriteLine("=======================");
            foreach (var icingaServiceStateView in filterHost.Take(10))
            {
                Console.WriteLine(icingaServiceStateView);
            }

            Console.WriteLine("=======================");
            Console.WriteLine("Filter : " + filter);
        }

        /// <summary>
        /// The e store front url test.
        /// </summary>
        [TestMethod]
        [TestCategory("TStarTel")]
        public void eStoreFrontUrlTest()
        {
            var icingaRepo = new IcingaRepository(GetIcingaConfig);
            var serviceAll = icingaRepo.GetAllServiceData;

            // foreach (var icingaServiceStateView in serviceAll.Take(10))
            // {
            // Console.WriteLine(icingaServiceStateView);
            // }
            Assert.AreNotEqual(0, serviceAll.Count);

            var filter = new IcingaServiceStateFilter
            {
                HostGroup = "estore",
                HostAlias = "VMA021 VMA022 VMA023 VMA033 VMA034 VMA035",
                ServiceDisplayName = "URL"
            };
            var filterHost = serviceAll.Filter(filter);

            Assert.AreNotEqual(serviceAll.Count, filterHost.Count);

            Console.WriteLine(" Number in the Group: #" + filterHost.Count);
            Console.WriteLine("=======================");
            foreach (var icingaServiceStateView in filterHost.Take(10))
            {
                Console.WriteLine(icingaServiceStateView);
            }

            Console.WriteLine("=======================");
            Console.WriteLine("Filter : " + filter);
        }

        /// <summary>
        /// The e store backend url test.
        /// </summary>
        [TestMethod]
        [TestCategory("TStarTel")]
        public void eStoreBackendUrlTest()
        {
            var icingaRepo = new IcingaRepository(GetIcingaConfig);
            var serviceAll = icingaRepo.GetAllServiceData;

            // foreach (var icingaServiceStateView in serviceAll.Take(10))
            // {
            // Console.WriteLine(icingaServiceStateView);
            // }
            Assert.AreNotEqual(0, serviceAll.Count);

            var filter = new IcingaServiceStateFilter
            {
                HostGroup = "estore",
                HostAlias = "VMA025 VMA024",
                ServiceDisplayName = "URL"
            };
            var filterHost = serviceAll.Filter(filter);

            Assert.AreNotEqual(serviceAll.Count, filterHost.Count);

            Console.WriteLine(" Number in the Group: #" + filterHost.Count);
            Console.WriteLine("=======================");
            foreach (var icingaServiceStateView in filterHost.Take(10))
            {
                Console.WriteLine(icingaServiceStateView);
            }

            Console.WriteLine("=======================");
            Console.WriteLine("Filter : " + filter);
        }

        /// <summary>
        /// The e store vmb cpu test.
        /// </summary>
        [TestMethod]
        [TestCategory("TStarTel")]
        public void eStoreVmbCpuTest()
        {
            var icingaRepo = new IcingaRepository(GetIcingaConfig);
            //icingaRepo.IcingaConfiguration.CacheDatabaseTime = TimeSpan.FromHours(1);

            var filter = new IcingaServiceStateFilter
            {
                HostGroup = "estore",
                HostAlias = "VMA VMF",
                ServiceDisplayName = "CPU"
            };

            var filterHost = icingaRepo.GetPerformanceRawViews(filter);

            Assert.AreNotEqual(0, filterHost.Count);

            Console.WriteLine(" Number in the Group: #" + filterHost.Count);
            Console.WriteLine("=======================");
            //foreach (var icingaServiceStateView in filterHost.Take(10))
            //{
            //    Console.WriteLine(icingaServiceStateView);
            //}
            foreach (var result in filterHost
                .Select(s => new { s.ServiceDisplayName, s.IcingaPerfValue })
                )
            {
                Console.WriteLine(result.ToJson());
            }


            foreach (var result in filterHost
                .Where(i => i.IcingaPerfValue.Description.Contains("idle"))
                .Select(s => s.IcingaPerfValue))
            {
                Console.WriteLine(result);
            }
            var totalAvg = filterHost
                .Where(i => i.IcingaPerfValue.Description.Contains("idle"))
                .Select(s => s.IcingaPerfValue.Amount).Average();

            Console.WriteLine("Average Idle: " + totalAvg);
            Console.WriteLine("Average Usage: " + (100 - totalAvg));

            Console.WriteLine("=======================");
            Console.WriteLine("Filter : " + filter);
        }

        /// <summary>
        /// The e store vmb mem test.
        /// </summary>
        [TestMethod]
        [TestCategory("TStarTel")]
        public void eStoreVmbMemTest()
        {
            var icingaRepo = new IcingaRepository(GetIcingaConfig);

            var filter = new IcingaServiceStateFilter
            {
                HostGroup = "estore",
                HostAlias = "VMA VMF",
                ServiceDisplayName = "Mem"
            };
            var filterHost = icingaRepo.GetPerformanceRawViews(filter);

            Assert.AreNotEqual(0, filterHost.Count);

            Console.WriteLine(" Number in the Group: #" + filterHost.Count);
            Console.WriteLine("=======================");

            //Console.WriteLine(filterHost.Take(10).ToJson());
            //Console.WriteLine("=======================");

            var memoryTotal =
                filterHost.Where(w => w.IcingaPerfValue.Description.Contains("#4"))
                    .Select(s => s.IcingaPerfValue);

            Console.WriteLine(memoryTotal.ToJson());
            Console.WriteLine("=======================");
            var memoryUsage =
                filterHost.Where(w => w.IcingaPerfValue.Description.Contains("#1"))
                    .Select(s => s.IcingaPerfValue);

            Console.WriteLine(memoryUsage.ToJson());
            Console.WriteLine("=======================");
            double totalPercent = memoryUsage.Sum(a => a.Amount).Percent(memoryTotal.Sum(a => a.Amount));
            Console.WriteLine("Total Usage %: " + totalPercent);

            Console.WriteLine("=======================");
            Console.WriteLine("Filter : " + filter);
        }

        /// <summary>
        /// The e store vmb disk test.
        /// </summary>
        [TestMethod]
        [TestCategory("TStarTel")]
        public void eStoreVmbDiskTest()
        {
            if (!Unit.ArealyRegistered("#"))
            {
                Unit.CreateNew("#");
            }

            var t = Measurable.Parse("33003.3 #");

            var icingaRepo = new IcingaRepository(GetIcingaConfig);

            var filter = new IcingaServiceStateFilter
            {
                HostGroup = "estore",
                HostAlias = "VMA VMF",
                ServiceDisplayName = "Disk"
            };
            var filterHost = icingaRepo.GetPerformanceRawViews(filter);

            Assert.AreNotEqual(0, filterHost.Count);

            Console.WriteLine(" Number in the Group: #" + filterHost.Count);
            Console.WriteLine("=======================");

            //Console.WriteLine(filterHost.Take(10).ToJson());
            //Console.WriteLine("=======================");

            Unit bit = Unit.CreateNew("b");
            Unit B = bit * 8;
            Unit.Register(ref B, "B");
            Unit Kb = bit * 1000;
            Unit.Register(ref Kb, "Kb");
            Unit KB = B * 1000;
            Unit.Register(ref KB, "KB");

            Unit Mb = Kb * 1000;
            Unit.Register(ref Mb, "Mb");

            Unit MB = KB * 1000;
            Unit.Register(ref MB, "MB");

            Unit Gb = Mb * 1000;
            Unit.Register(ref Gb, "Gb");

            Unit GB = MB * 1000;
            Unit.Register(ref GB, "GB");

            var diskTotal =
                filterHost.Where(w => w.IcingaPerfValue.Description.Contains("#4"))
                    .Select(s => s.IcingaPerfValue);

            var mTotal = diskTotal.Select(s => Measurable.Parse(s.Amount + " " + s.Unit)
                );

            //Console.WriteLine(mTotal.ToJson());
            //Console.WriteLine(diskTotal.ToJson());
            Console.WriteLine("=======================");
            var diskUsage =
                filterHost.Where(w => w.IcingaPerfValue.Description.Contains("#1"))
                    .Select(s => s.IcingaPerfValue);


            var mUsage = diskUsage.Select(s => Measurable.Parse(s.Amount + " " + s.Unit)
               );
            foreach (var measurable in mUsage)
            {
                Console.WriteLine(measurable.ToString() + "=" + measurable.ConvertTo(MB).ToString());
            }
            var usagePercent = mUsage.Sum(m => m.ConvertTo(MB).Amount).Percent(mTotal.Sum(m => m.ConvertTo(MB).Amount));
            Console.WriteLine("Usage %" + usagePercent);

            //Console.WriteLine(mUsage.ToJson());
            //Console.WriteLine(memoryUsage.ToJson());
            Console.WriteLine("=======================");
            double totalPercent = diskUsage.Sum(a => a.Amount).Percent(diskTotal.Sum(a => a.Amount));
            Console.WriteLine("Total Usage %: " + totalPercent);

            Console.WriteLine("=======================");
            Console.WriteLine("Filter : " + filter);

        }
        
    }
}