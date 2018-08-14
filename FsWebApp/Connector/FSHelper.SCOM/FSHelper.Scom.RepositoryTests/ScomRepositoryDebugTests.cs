using System;
using System.Linq;
using System.Threading.Tasks;
using Foreshow.Helper.Repository.Model;
using FSHelper.Scom.Model;
using FSHelper.Scom.Repository;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Foreshow.Helper.Model.DB;

namespace FSHelper.Scom.RepositoryTests
{
    [TestClass]
    public class ScomRepositoryDebugTests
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
                    Database = "OperationsManager",
                    DataSource = "172.16.88.194",
                    IntegratedSecuity = false,
                    UserName = "dashboard",
                    Password = "P@ssw0rd"
                };

                return new ScomConfiguration(dbSetting);
            }
        }

        [TestMethod()]
        public async Task GetHealthStateAlertStateDebugTest()
        {
            IScomRepository scomRepo = new ScomRepository(GetScomConfiguration);
            var scomfilter = new ScomHealthStateDataFilter()
            {
                EntityFullName = "servicestate",
                MonitorName= @"\.servicestate\."
            };

            var filterState = await scomRepo.GetHealthStateDataViewsAsync(scomfilter);
            
            Assert.AreNotEqual(0, filterState.Count);
            Console.WriteLine("Filterd Data: " + filterState.Count);

            foreach (var scomState in filterState.Take(10))
            {
                Console.Write(scomState);
            }
        }
    }
}
