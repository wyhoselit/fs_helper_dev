using System;
using System.Threading.Tasks;
using Foreshow.Helper;
using FsHelper.Zabbix.Models;
using FsHelper.Zabbix.Repository;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FsHelper.Zabbix.RepositoryTests.HealthState
{
    [TestClass]
    public class ZabbixRepositoryTests
    {
        private readonly ZabbixConfiguration _config = new ZabbixConfiguration
        {
            Mysql = new MysqlDbSetting
            {
                Server = "10.2.80.10",
                //Database = "zabbixtppingoff",
                //Database = "zabbixtp",
                //Database =  "zabbix",
                Database = "zabbixtwm",

                UserName = "zabbix",
                Password = "zabbix"
            }
        };

        [TestMethod()]
        public async Task GetAllHealhStateDataViewsAsyncTest()
        {
            var repo = new ZabbixRepository(_config);
            var stateViews = await repo.GetAllHealhStateDataViewsAsync();


            Assert.AreNotEqual(0, stateViews.Count);
            Console.WriteLine($"Total : {stateViews.Count}");

            foreach (var view in stateViews)
            {
                Console.WriteLine($"Host: {view.Host} / HostName: {view.HostName} / HealthState: {view.HealthState.ToString()}");
                Console.WriteLine($"Groups: {view.Groups} ");
                Console.WriteLine($"ItemName: {view.ItemName} / ItemKey: {view.ItemKey}");
                Console.WriteLine($"lastVal: {view.Value} / Update: {view.UpdateTime}");

                Console.WriteLine("=".Repeat(60));
            }
        }
        
    }
}