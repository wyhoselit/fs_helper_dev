using FsHelper.Zabbix.Repository;
using System;
using System.Threading.Tasks;
using Foreshow.Helper;
using FsHelper.Zabbix.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FsHelper.Zabbix.Repository.Tests
{
    [TestClass]
    public class ZabbixRepositoryTests
    {
        [TestMethod]
        public void ZabbixRepositoryTest()
        {
            var config = new ZabbixConfiguration
            {
                Mysql = new MysqlDbSetting
                {
                    Server = "10.2.80.10",
                    Database = "zabbixtp",
                    UserName = "zabbix",
                    Password = "zabbix"
                }
            };
            var repo = new ZabbixRepository(config);

            Assert.AreEqual(true, repo.DbConnectionStatus.Status, repo.DbConnectionStatus.ToJson());
        }

        [TestMethod]
        public void ZabbixRepositoryMysqlPortErrorTest()
        {
            var config = new ZabbixConfiguration
            {
                Mysql = new MysqlDbSetting
                {
                    Server = "10.2.80.10",
                    Port = 3333,
                    Database = "zabbixtp",
                    UserName = "zabbix",
                    Password = "zabbix"
                }
            };
            var repo = new ZabbixRepository(config);
            var dbStatus = repo.DbConnectionStatus;

            Assert.AreNotEqual(true, dbStatus.Status, dbStatus.ToJson());

            Console.WriteLine(dbStatus.ToJson());
        }


        [TestMethod]
        public void ZabbixRepositoryMysqlServerErrorTest()
        {
            var config = new ZabbixConfiguration
            {
                Mysql = new MysqlDbSetting
                {
                    Server = "10.80.80.10",
                    Port = 3306,
                    Database = "zabbixtp",
                    UserName = "zabbix",
                    Password = "zabbix"
                }
            };
            var repo = new ZabbixRepository(config);
            var dbStatus = repo.DbConnectionStatus;

            Assert.AreNotEqual(true, dbStatus.Status, dbStatus.ToJson());

            Console.WriteLine(dbStatus.ToJson());
        }
        [TestMethod]
        public void ZabbixRepositoryMysqlDBErrorTest()
        {
            var config = new ZabbixConfiguration
            {
                Mysql = new MysqlDbSetting
                {
                    Server = "10.2.80.10",
                    Port = 3306,
                    Database = "zabbixnon",
                    UserName = "zabbix",
                    Password = "zabbix"
                }
            };
            var repo = new ZabbixRepository(config);
            var dbStatus = repo.DbConnectionStatus;

            Assert.AreNotEqual(true, dbStatus.Status, dbStatus.ToJson());

            Console.WriteLine(dbStatus.ToJson());
        }


        [TestMethod]
        public void ZabbixRepositoryMysqlUserErrorTest()
        {
            var config = new ZabbixConfiguration
            {
                Mysql = new MysqlDbSetting
                {
                    Server = "10.2.80.10",
                    Port = 3306,
                    Database = "zabbix",
                    UserName = "zabbixnon",
                    Password = "zabbix"
                }
            };
            var repo = new ZabbixRepository(config);
            var dbStatus = repo.DbConnectionStatus;

            Assert.AreNotEqual(true, dbStatus.Status, dbStatus.ToJson());

            Console.WriteLine(dbStatus.ToJson());
        }
        
    }
}