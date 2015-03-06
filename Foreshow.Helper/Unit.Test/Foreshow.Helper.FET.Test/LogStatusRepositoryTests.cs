using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using Foreshow.Helper.FET.Model;
using Microsoft.VisualStudio.TestTools.UnitTesting;

// ReSharper disable once CheckNamespace
namespace Foreshow.Helper.FET.Tests
{
    [TestClass]
    public class LogStatusRepositoryTests
    {
        private static readonly LogFileConfiguration CONFIG = new LogFileConfiguration
        {
            LogFolder = @"SampleLog\LogStatus"
        };

        /// <summary>
        ///     The _traffic repo we call in this class.
        /// </summary>
        private readonly LogStatusRepository _logStatusRepo = new LogStatusRepository(CONFIG);

        #region LogStatusRepo

        [TestCategory("LogStatus.Repo.FirstTime")]
        [TestMethod]
        [Ignore]
        public void FirstTimeRunTrafficRepoAndGetDataTest()
        {
            //Delete all Files in Log Folder;
            InitTestCleanLogFolder();
            Stopwatch thisTimer = Stopwatch.StartNew();
            LogStatusNodes logStatusNodes = _logStatusRepo.GetAllLogStatusNodes();
            Assert.AreNotEqual(0, logStatusNodes.Count);

            thisTimer.Stop();
            Console.WriteLine("Span Time: {0}", thisTimer.Elapsed.ToFriendlyDisplay());
        }

        public void InitTestCleanLogFolder()
        {
            File.Delete(_logStatusRepo.Configuration.IndexFile);
            Console.WriteLine("{0} File", _logStatusRepo.Configuration.IndexFile);
            Assert.AreEqual(false, File.Exists(_logStatusRepo.Configuration.IndexFile));


            Console.WriteLine("{0} Folder Delete", _logStatusRepo.Configuration.HistoryFolder);
            Directory.Delete(_logStatusRepo.Configuration.HistoryFolder, true);

            Console.WriteLine("{0} Folder Delete", _logStatusRepo.Configuration.CacheFolder);
            Directory.Delete(_logStatusRepo.Configuration.CacheFolder, true);

            Console.WriteLine("{0} Folder Delete", _logStatusRepo.Configuration.BackupFolder);
            Directory.Delete(_logStatusRepo.Configuration.BackupFolder, true);
        }

        #endregion

        [TestMethod]
        [TestCategory("LogStatus.Repo.Raw")]
        public void GetAllLogStatusNodesAllTest()
        {
            LogStatusNodes logStatusNodes = _logStatusRepo.GetAllLogStatusNodes();
            Assert.AreNotEqual(0, logStatusNodes.Count);
            logStatusNodes.PrintLogStatusNode();
        }

        [TestMethod]
        [TestCategory("LogStatus.Repo.Raw")]
        public void GetAllLogStatusNodesFilterTest()
        {
            var filter = new LogStatusFilter
            {
                LogType = "T.T"
                ,
                HostName = "APAU00051 APCH00096 G0085-AAR-E01"
            };
            LogStatusNodes logStatusNodes = _logStatusRepo.GetAllLogStatusNodes(filter);
            Assert.AreNotEqual(0, logStatusNodes.Count);
            logStatusNodes.PrintLogStatusNode();
        }

        [TestMethod]
        [TestCategory("LogStatus.Repo.Raw")]
        public void GetAllLogStatusNodesFilterEmptyWhenNotFoundTest()
        {
            var filter = new LogStatusFilter
            {
                LogType = "NA"
            };
            LogStatusNodes logStatusNodes = _logStatusRepo.GetAllLogStatusNodes(filter);
            Assert.AreEqual(0, logStatusNodes.Count);
            logStatusNodes.PrintLogStatusNode();
        }

        [TestMethod]
        public void GetTypeGroupAllTest()
        {
            List<LogStatusGroupView> groupView = _logStatusRepo.GetTypeGroup();
            Assert.AreNotEqual(0, groupView.Count);
            groupView.PrintLogStatusGroup();
        }

        [TestMethod]
        public void GetTypeGroupFilterTest()
        {
            var filter = new LogStatusFilter
            {
                LogType = "Syslog"
            };
            List<LogStatusGroupView> groupView = _logStatusRepo.GetTypeGroup(filter);
            Assert.AreNotEqual(0, groupView.Count);
            groupView.PrintLogStatusGroup();
        }

        [TestMethod]
        public void GetTypeGroupFilterEmptyWhenNotFoundTest()
        {
            var filter = new LogStatusFilter
            {
                LogType = "Syslog1"
            };
            List<LogStatusGroupView> groupView = _logStatusRepo.GetTypeGroup(filter);
            Assert.AreEqual(0, groupView.Count);
            groupView.PrintLogStatusGroup();
        }

        [TestMethod]
        public void GetTypeStatusGroupAllTest()
        {
            List<LogStatusGroupView> groupView = _logStatusRepo.GetTypeStatusGroup();
            Assert.AreNotEqual(0, groupView.Count);
            groupView.PrintLogStatusGroup();
        }

        [TestMethod]
        public void GetTypeStatusGroupFilterTest()
        {
            var filter = new LogStatusFilter
            {
                LogType = "Syslog"
            };
            List<LogStatusGroupView> groupView = _logStatusRepo.GetTypeStatusGroup(filter);
            Assert.AreNotEqual(0, groupView.Count);
            groupView.PrintLogStatusGroup();
        }

        [TestMethod]
        public void GetTypeStatusGroupEmptyWhenNotFoundTest()
        {
            var filter = new LogStatusFilter
            {
                LogType = "Syslog1"
            };
            List<LogStatusGroupView> groupView = _logStatusRepo.GetTypeStatusGroup(filter);
            Assert.AreEqual(0, groupView.Count);
            groupView.PrintLogStatusGroup();
        }

        [TestMethod]
        public void GetTypeDescription2GroupAllTest()
        {
            List<LogStatusGroupView> groupView = _logStatusRepo.GetTypeDescription2Group();
            Assert.AreNotEqual(0, groupView.Count);
            groupView.PrintLogStatusGroup();
        }

        [TestMethod]
        public void GetTypeDescription2GroupFilterTest()
        {
            var filter = new LogStatusFilter
            {
                LogType = "T.T"
            };
            List<LogStatusGroupView> groupView = _logStatusRepo.GetTypeDescription2Group(filter);
            Assert.AreNotEqual(0, groupView.Count);
            groupView.PrintLogStatusGroup();
        }

        [TestMethod]
        public void GetTypeDescription2GroupEmptyWhenNotFoundTest()
        {
            var filter = new LogStatusFilter
            {
                LogType = "Syslog1"
            };
            List<LogStatusGroupView> groupView = _logStatusRepo.GetTypeDescription2Group(filter);
            Assert.AreEqual(0, groupView.Count);
            groupView.PrintLogStatusGroup();
        }


        [TestMethod]
        public void LogStatusRepositoryTest()
        {
            Assert.Fail();
        }

        [TestMethod]
        public void LogStatusRepositoryTest1()
        {
            Assert.Fail();
        }
    }

    public static class PrintExtensionsLogStatus
    {
        public static void PrintLogStatusNode(this IEnumerable<LogStatusNode> logStatusNodes, string title = "",
            int limit = 5)
        {
            if (String.Equals(title, ""))
                Console.WriteLine(title);
            Console.WriteLine("=== === === === === === === === " + "\n\n");
            foreach (LogStatusNode logStatusNode in logStatusNodes
                .Take(limit))
            {
                Console.WriteLine(logStatusNode.Information);
                //Console.WriteLine(logStatusNode.ToString());
            }

            Console.WriteLine("  =====    =====    =====    =====  " + "\n\n");
        }
    }

    public static class PrintExtensionsLogStatusGroup
    {
        public static void PrintLogStatusGroup(this IEnumerable<LogStatusGroupView> groupViews, string title = "",
            int limit = 5)
        {
            if (String.Equals(title, ""))
                Console.WriteLine(title);
            Console.WriteLine("=== === === === === === === === " + "\n\n");
            foreach (LogStatusGroupView groupView in groupViews
                .Take(limit))
            {
                Console.WriteLine(groupView.Information);
            }

            Console.WriteLine("  =====    =====    =====    =====  " + "\n\n");
        }
    }
}