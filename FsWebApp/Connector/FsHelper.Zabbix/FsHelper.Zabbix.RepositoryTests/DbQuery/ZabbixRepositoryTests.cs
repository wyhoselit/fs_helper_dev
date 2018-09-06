using System;
using Foreshow.Helper;
using FsHelper.Zabbix.Models;
using FsHelper.Zabbix.Repository;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FsHelper.Zabbix.RepositoryTests.DbQuery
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
                Database = "zabbixtwm",

                UserName = "zabbix",
                Password = "zabbix"
            }
        };

        [TestMethod]
        public void ZabbixRepositoryTest()
        {
            var repo = new ZabbixRepository(_config);

            Assert.AreEqual(true, repo.DbConnectionStatus.Status, repo.DbConnectionStatus.ToJson());
        }

        [TestMethod]
        public void GetLastDataTest()
        {
            var repo = new ZabbixRepository(_config);

            var lastDatas = repo.GetLastData();

            Assert.AreNotEqual(0, lastDatas.Count);
            Console.WriteLine($"Total : {lastDatas.Count}");
            foreach (var lastData in lastDatas)
            {
                Console.WriteLine($"Host: {lastData.Host} / HostName: {lastData.HostName}");
                Console.WriteLine($"ItemName: {lastData.ItemName} / ItemKey: {lastData.ItemKey}");
                Console.WriteLine($"lastVal: {lastData.Value} / Update: {lastData.UpdateTime}");
                Console.WriteLine("=".Repeat(60));
            }
        }


        [TestMethod()]
        public void GetHostGroupsTest()
        {
            var repo = new ZabbixRepository(_config);

            var hostGroups = repo.GetHostGroups;

            Assert.AreNotEqual(0, hostGroups.Count);
            Console.WriteLine($"Total : {hostGroups.Count}");
            foreach (var hostGroup in hostGroups)
            {
                Console.WriteLine($"Host: {hostGroup.HostId} / Groups: {hostGroup.Groups}");
                Console.WriteLine("=".Repeat(60));
            }
        }
    }
}