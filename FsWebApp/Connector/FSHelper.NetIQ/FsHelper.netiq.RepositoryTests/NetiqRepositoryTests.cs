using System.Threading;
using Foreshow.Helper.Repository;
using FsHelper.Netiq.Repository;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FsHelper.Netiq.Repository.Tests
{
    #region

    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    using Foreshow.Helper;
    using Foreshow.Helper.Repository.Model;

    using FsHelper.Netiq.Model;
    using FsHelper.Netiq.Repository.Performance;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    #endregion

    [TestClass]
    public class NetiqRepositoryTests
    {
        private INetiqRepository _netiqRepo;

        [TestInitialize]
        public void RepoInit()
        {
            _netiqRepo = new NetiqRepository(GetConfig);
        }

        public NetiqConfiguration GetConfig
        {
            get
            {
                var dbsetting = new DbSetting { DataSource = ".", Database = "QDBDemo", IntegratedSecuity = true };
                dbsetting = new DbSetting
                {
                    DataSource = ".",
                    Database = "QDBDemo",
                    IntegratedSecuity = false,
                    UserName = "dashboard",
                    Password = "dashboard"
                };
                dbsetting = new DbSetting
                {
                    DataSource = ".",
                    Database = "QDBfpg",
                    IntegratedSecuity = false,
                    UserName = "dashboard",
                    Password = "dashboard"
                };
                dbsetting = new DbSetting
                {
                    DataSource = "10.2.5.15",
                    Database = "qdbtp",
                    IntegratedSecuity = false,
                    UserName = "dashboard",
                    Password = "dashboard"
                };
                dbsetting = new DbSetting
                {
                    DataSource = "10.2.10.20",
                    Database = "qdbtp",
                    IntegratedSecuity = false,
                    UserName = "dashboard",
                    Password = "dashboard"
                };
                return new NetiqConfiguration(dbsetting);
            }
        }
        [TestMethod]
        public async Task MutliThreadUsageTest()
        {
            var configList = new List<NetiqConfiguration>();
            configList.Add(
               new NetiqConfiguration(new DbSetting
               {
                   DataSource = "10.2.10.20",
                   Database = "qdbtp",
                   IntegratedSecuity = false,
                   UserName = "dashboard",
                   Password = "dashboard"
               })
                );
            configList.Add(
               new NetiqConfiguration(new DbSetting
               {
                   DataSource = "10.2.10.20",
                   Database = "qdb",
                   IntegratedSecuity = false,
                   UserName = "dashboard",
                   Password = "dashboard"
               })
                );
            configList.Add(
               new NetiqConfiguration(new DbSetting
               {
                   DataSource = "10.2.10.20",
                   Database = "QDBMoeaBoe",
                   IntegratedSecuity = false,
                   UserName = "dashboard",
                   Password = "dashboard"
               })
                );
            await Task.Run(() => Parallel.ForEach(configList,
                //new ParallelOptions { MaxDegreeOfParallelism = MaxParallel },
                c =>
                {
                    Console.WriteLine(DateTime.Now+ ":"+ c.GetConfigId());
                    CheckMultiThread(c);
                    //CheckLazyThread(c);
                }));

        }

        private static readonly object ThreadLock = new object();
        public void CheckLazyThread(NetiqConfiguration config)
        {
            var repo = new NetiqRepository();
            lock (ThreadLock)
            {

                var repoInst = new Lazy<NetiqRepository>(() => new NetiqRepository(config), LazyThreadSafetyMode.ExecutionAndPublication);
                 repo = repoInst.Value;
            }
            using(repo)
            {
                Thread.Sleep((int)TimeSpan.FromSeconds(5).TotalMilliseconds);
                repo.DataContext.ChangeDatabase(config.NetiqDb);
                Console.WriteLine(DateTime.Now + $": Lazy configid: {config.GetConfigId()}" + " / repo id : " + repo.NetiqConfiguration.GetConfigId());

            }
            
        }

        public void CheckMultiThread(NetiqConfiguration config)
        {

            using (var repo = new NetiqRepository(config))
            {
                Console.WriteLine($"{repo.NetiqConfiguration.GetConfigId()}HealthState:" + repo.GetHealthStateDataViews().Count);
                //Thread.Sleep((int)TimeSpan.FromSeconds(5).TotalMilliseconds);
                //repo.DataContext.ChangeDatabase(config.NetiqDb);
                Console.WriteLine(DateTime.Now + $": configid: {config.GetConfigId()}" 
                    +" / repo id : " + repo.NetiqConfiguration.GetConfigId()
                    + " / database : " + repo.DataContext.Database.Connection.ConnectionString
                    );
            }
        }

        [TestMethod()]
        public void GetHealthStateDataViewTest()
        {
            var repoData = _netiqRepo.GetPerformanceDataViews();
            var allHealthState = _netiqRepo.GetHealthStateDataViews();

            Assert.AreNotEqual(0, allHealthState.Count, _netiqRepo.RepoOperationStatus.ToJson());
            Console.WriteLine("All Health State Count:" + allHealthState.Count);

            foreach (var netiqHealthStateDataView in allHealthState.Take(10))
            {

                Console.WriteLine("{0}:{1} {2}", netiqHealthStateDataView.MachineName,
                    netiqHealthStateDataView.ObjectName, netiqHealthStateDataView.HealthState);
            }
        }

        [TestMethod]
        public void CheckHealthStateFilterTest()
        {
            var allPerf = _netiqRepo.GetPerformanceDataViews();

            var urlFilter = new NetiqPerformanceDataFilter()
            {
                KSLegend = "url"
            };
            var url = allPerf.Filter(urlFilter);
            Assert.AreNotEqual(0, url.Count);

            Console.WriteLine(urlFilter.ToJsonNullIgnore() + "=" + url.Count);

            url.ForEach(f => Console.WriteLine("{0}-{1}:{2}",
                                                                    f.MachineName,
                                                                    f.KSLegend,
                                                                    f.Units));

            var pingFilter = new NetiqPerformanceDataFilter()
            {
                ModLegend = "pingmachine !response"
            };
            var ping = allPerf.Filter(pingFilter);
            Assert.AreNotEqual(0, ping.Count);
            Console.WriteLine(pingFilter.ToJsonNullIgnore() + "=" + ping.Count);
            ping.ForEach(f => Console.WriteLine("{0}-{1}:{2}",
                                                                    f.MachineName,
                                                                    f.KSLegend,
                                                                    f.Units));

            var updownFilter = new NetiqPerformanceDataFilter()
            {
                Units = "up-down"
            };
            var updown = allPerf.Filter(updownFilter);

            Assert.AreNotEqual(0, updown.Count);
            Console.WriteLine(updownFilter.ToJsonNullIgnore() + "=" + updown.Count);
            updown.ForEach(f => Console.WriteLine("{0}-{1}:{2}",
                                                                    f.MachineName,
                                                                    f.KSLegend,
                                                                    f.Units));

        }

        [TestMethod]
        public void GetAllPerformanceDataViewsTest()
        {
            var allPerf = _netiqRepo.GetAllPerformanceDataViewsFromDb;
            Assert.AreNotEqual(0, allPerf.Count);

            Console.WriteLine("All Perf Count:" + allPerf.Count);

            Assert.AreNotEqual(0, allPerf.Count(v => !v.Views.IsEmpty()));
            Console.WriteLine("All Data.");

            Console.WriteLine(allPerf.ToJsonNullIgnore());
            //foreach (var netiqPerf in allPerf.Take(10))
            //{
            //    Console.WriteLine(netiqPerf.ToJsonNullIgnore());
            //}
        }

        [TestMethod]
        public void GetPerformanceDataViewsTest()
        {
            var getPerf = _netiqRepo.GetPerformanceDataViews();
            Assert.AreNotEqual(0, getPerf.Count);
            foreach (var netiqPerf in getPerf.Take(10))
            {
                Console.WriteLine(netiqPerf.ToJsonNullIgnore());
            }
        }

        [TestMethod]
        public void GetPerformanceDataViewsFilterTest()
        {
            var getPerf = _netiqRepo.GetPerformanceDataViews();
            Assert.AreNotEqual(0, getPerf.Count);
            foreach (var netiqPerf in getPerf.Take(10))
            {
                Console.WriteLine(netiqPerf.ToJsonNullIgnore());
            }
        }

        public void CheckMaintenanceMode(int value)
        {
            Console.WriteLine("value check: {0} - {1}", value, IsMaintainanceMode(value));
            Console.WriteLine();
            Console.WriteLine("MC_MACHINE_BLACKOUT: {0}", (value & 0x00004000));
            Console.WriteLine("MC_MACHINE_SCHED_MACHINE_MAINT: {0}", (value & 0x00000100));
            Console.WriteLine("MC_MACHINE_SCHED_SERVER_MAINT: {0}", (value & 0x00000200));
            Console.WriteLine("====================");
        }

        public bool IsMaintainanceMode(int objStatus)
        {
            return (objStatus & 0x00004000) > 0 || (objStatus & 0x00000100) > 0;
        }

        [TestMethod]
        public void CheckBitwiseTest()
        {
            var checklist = new List<int>
                                {
                                    268451846,
                                    268435462,
                                    0,
                                    -1879048124,
                                    268435462,
                                    335544320,
                                    268435460,
                                    335548416,
                                    -1711259644,
                                    -1879048192,
                                    268451908,
                                    268435524,
                                    402653184,
                                    268435456,
                                    1073741824,

                                };
            foreach (var i in checklist)
            {
                CheckMaintenanceMode(i);
            }

            Console.WriteLine(0x80000000);
            //Console.WriteLine("{0}--> ", 0x40);
            //Console.WriteLine("{0}--> ", 0x08000000);
            //Console.WriteLine(0x00080000);
            //Console.WriteLine(0x00004000);

            //Console.WriteLine(0x00000100);
            //Console.WriteLine(0x00000200);
            //Console.WriteLine(0xFF);
            //Console.WriteLine(0x1);
            //Console.WriteLine(0x2);
            //Console.WriteLine(0x8);
            //Console.WriteLine(0x20);
            //Console.WriteLine(0x100);

            //Byte[] bytes1 = { 0xEC, 0x00, 0x00, 0x00 };
            //Console.WriteLine("{0}--> 0x{1:X4} ({1:N0})", FormatBytes(bytes1),
            //                                BitConverter.ToInt32(bytes1, 0));
            //// Create an Integer from the upper four bytes of a byte array.
            //Byte[] bytes2 = BitConverter.GetBytes(Int64.MaxValue / 2);
            //Console.WriteLine("{0}--> 0x{1:X4} ({1:N0})", FormatBytes(bytes2),
            //                                BitConverter.ToInt32(bytes2, 4));

            //// Round-trip an integer value.
            //int original = (int)Math.Pow(16, 3);
            //Byte[] bytes3 = BitConverter.GetBytes(original);
            //int restored = BitConverter.ToInt32(bytes3, 0);
            //Console.WriteLine("0x{0:X4} ({0:N0}) --> {1} --> 0x{2:X4} ({2:N0})", original,
            //                  FormatBytes(bytes3), restored);
        }

        private static string FormatBytes(Byte[] bytes)
        {
            string value = "";
            foreach (var byt in bytes)
            {
                value += String.Format("{0:X2} ", byt);
            }

            return value;
        }

    }
}