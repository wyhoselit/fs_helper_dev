using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper.FET.Helpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace Foreshow.Helper.FET.Helpers.Tests
{
    [TestClass()]
    public class TrafficFolderManageEngineTests
    {
        [TestMethod()]
        [TestCategory("Traffic.FolderManagement")]
        public void LogFolderManagementTest()
        {
            Assert.Fail();
        }

        [TestMethod()]
        [TestCategory("Traffic.FolderManagement")]
        public void CleanBackupFolderTest()
        {
            Assert.Fail();
        }

        [TestMethod()]
        [TestCategory("Traffic.FolderManagement")]
        public void TrafficFolderManageEngineTest()
        {
            Assert.Fail();
        }

        [TestMethod()]
        [TestCategory("Traffic.FolderManagement")]
        public void TrafficFolderManageEngineTest1()
        {
            Assert.Fail();
        }

        [TestMethod()]
        [TestCategory("Traffic.FolderManagement")]
        public void LogFolderManagementTest1()
        {
            Assert.Fail();
        }

        [TestMethod()]
        [TestCategory("Traffic.FolderManagement")]
        public void CleanBackupFolderTest1()
        {
            Assert.Fail();
        }

        [TestMethod()]
        [TestCategory("Traffic.FolderManagement")]
        public void TrafficFolderManageEngineTest2()
        {
            Assert.Fail();
        }

        [TestMethod()]
        [TestCategory("Traffic.FolderManagement")]
        public void TrafficFolderManageEngineTest3()
        {
            Assert.Fail();
        }

        [TestMethod()]
        [TestCategory("Traffic.FolderManagement")]
        public void LogFolderInformationTest()
        {
            TrafficFolderManageEngine engine = new TrafficFolderManageEngine();
            engine.Configuration.LogFolder = "SampleLog\\Traffic";
            Console.WriteLine("Log Folder Information.");
            Console.WriteLine(engine.LogFolderInformation());

        }
    }
}
