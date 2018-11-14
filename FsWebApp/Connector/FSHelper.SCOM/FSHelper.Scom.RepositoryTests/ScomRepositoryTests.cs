using Foreshow.Helper;
using FSHelper.Scom.Repository;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FSHelper.Scom.Repository.Tests
{
    #region

    using System;
    using System.Linq;
    using System.Threading.Tasks;

    using Foreshow.Helper.Repository.Model;

    using FSHelper.Scom.Model;
    using FSHelper.Scom.Repository.Performance;

    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using Foreshow.Helper.Model.DB;

    #endregion

    [TestClass]
    public class ScomRepositoryTests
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
                dbSetting = new DBSetting
                {
                    DataSource = ".",
                    Database = "OperationsManagerTrend",
                    IntegratedSecuity = false,
                    UserName = "dashboard",
                    Password = "dashboard"
                };
                dbSetting = new DBSetting
                {
                    DataSource = ".",
                    Database = "OperationsManagerTPOM",
                    IntegratedSecuity = false,
                    UserName = "dashboard",
                    Password = "dashboard"
                };
                dbSetting = new DBSetting()
                {
                    Database = "OperationsManager_TPMTW",
                    DataSource = "10.2.5.15",
                    IntegratedSecuity = false,
                    UserName = "dashboard",
                    Password = "dashboard"
                };
                dbSetting = new DBSetting()
                {
                    Database = "OperationsManager_TPMTW",
                    DataSource = "10.2.10.20,1433",
                    IntegratedSecuity = false,
                    UserName = "dashboard",
                    Password = "dashboard"
                };
                dbSetting = new DBSetting()
                {
                    DataSource = "10.2.10.26",
                    Database = "OperationsManager",
                    IntegratedSecuity = false,
                    UserName = "dashboard",
                    Password = "dashboard"
                };
                return new ScomConfiguration(dbSetting);
            }
        }

        [TestMethod]
        public void GetPerformanceFor2007Test()
        {
            var dbSetting = new DBSetting
            {
                DataSource = "172.16.88.1",
                Database = "OperationsManager_TWFPG",
                IntegratedSecuity = false,
                UserName = "dashboard",
                Password = "dashboard"
            };

            IScomRepository scomRepo = new ScomRepository(
                new ScomConfiguration(dbSetting)
                );
            var allperf = scomRepo.GetPerformanceDataViews();


        }
        [TestMethod]
        public async Task GetAllPerformanceDataViewsTest()
        {
            IScomRepository scomRepo = new ScomRepository(GetScomConfiguration);
            var allperf = await scomRepo.GetPerformanceDataViewsAsync();
            Assert.AreNotEqual(0, allperf.Count);
            Console.WriteLine("All Perf Data: " + allperf.Count);
            var filter = new ScomPerformanceDataFilter() { GroupDisplayNames = "fsdashboard" };
            foreach (var scomPerformanceDataView in allperf.Filter(filter).Take(10))
            {
                Console.Write(scomPerformanceDataView);
            }
        }

        [TestMethod]
        public void GetAllPerformanceDataViewsFromDbAsyncTest()
        {
            ScomRepository scomRepo = new ScomRepository(GetScomConfiguration);

            var asyncResult = scomRepo.GetAllPerformanceDataViewsFromDbAsync();
            Console.WriteLine("Other");
            Console.WriteLine("Other");
            Console.WriteLine("Other");

            Console.WriteLine(asyncResult.Result.Count);
        }

        [TestMethod()]
        public async Task GetHealthStateDataViewsAsyncTest()
        {
            IScomRepository scomRepo = new ScomRepository(GetScomConfiguration);
            var allState = await scomRepo.GetHealthStateDataViewsAsync();
            Assert.AreNotEqual(0, allState.Count);
            Console.WriteLine("All health Data: " + allState.Count);

            foreach (var scomState in allState.Where(w => w.RuleDisplayName.Match("object")).Take(10))
            {
                Console.Write(scomState);
            }
        }
        [TestMethod()]
        public async Task GetHealthStateDataViewsRemoteAsyncTest()
        {
            IScomRepository scomRepo = new ScomRepository(GetScomConfiguration);
            var allState = await scomRepo.GetHealthStateDataViewsAsync();
            Assert.AreNotEqual(0, allState.Count);
            Console.WriteLine("All health Data: " + allState.Count);

            foreach (var s in allState.Where(w => w.EntityFullName.Match(@"Microsoft\.SystemCenter\.")).Take(10))
            {
                Console.WriteLine($"{s.TopLevelHostDisplayName}, {s.EntityFullName}, {s.EntityDisplayName}");
            }
        }

        [TestMethod()]
        public async Task GetTopestHostLevelEntityTest()
        {
            ScomRepository scomRepo = new ScomRepository(GetScomConfiguration);
            var groups = await scomRepo.GetTopLevelHostGroupsAsync();

            foreach (var group in groups)
            {
                Console.WriteLine($"{group.TopLevelHostId}:{group.Groups}");
            }
        }

        [TestMethod()]
        public void GetAllParentTest()
        {
            Assert.Fail();
        }

        [TestMethod()]
        public void GetTopLevelHostGroupsAsyncTest()
        {
            Assert.Fail();
        }

        [TestMethod()]
        public void GetTopestHostLevelEntityTest1()
        {
            Assert.Fail();
        }

        [TestMethod()]
        public async Task GetAllAlertDataViewsFromDbTest()
        {
            ScomRepository scomRepo = new ScomRepository(GetScomConfiguration);

            var a = await scomRepo.GetAllAlertDataViewsFromDbAsync();

            Console.WriteLine($"{a.Count}");
        }

        [TestMethod()]
        public async Task GetTopLevelHostGroupsAsync_Check_FSDBGroup()
        {
            ScomRepository scomRepo = new ScomRepository(GetScomConfiguration);

            var g = await scomRepo.GetTopLevelHostGroupsAsync();

            Console.WriteLine("34042FC8-E697-112F-2D59-FA75423CA403");
            foreach (var item in g.Where(w => w.TopLevelHostId == new Guid("34042FC8-E697-112F-2D59-FA75423CA403")))
            {
                Console.WriteLine(item.Groups);
            }

            Console.WriteLine("All FsDB");
            foreach (var item in g.Where(w => w.Groups.Match ("fsdb")))
            {
                Console.WriteLine(item.Groups);
            }
            ;

        }
    }
}