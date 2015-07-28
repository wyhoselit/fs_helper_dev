using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using Foreshow.Helper.FET.Helpers;
using Foreshow.Helper.FET.Model;
using Microsoft.VisualStudio.TestTools.UnitTesting;

// ReSharper disable once CheckNamespace
namespace Foreshow.Helper.FET.Tests
{
    [TestClass]
    public class LogStatusRepositoryTests
    {
        
        /// <summary>
        ///     The _logStatus repo that we call in this class.
        /// </summary>
        private readonly LogStatusRepository _logStatusRepo = new LogStatusRepository(GetConfig());
        private static LogFileConfiguration GetConfig()
        {
            return new LogFileConfiguration
            {
                LogFolder = @"SampleLog\LogStatus",
                LogFormatType = LogFormatType.Overwrite
            };
        }


        #region LogStatusRepo

        [TestCategory("LogStatus.Repo.FirstTime")]
        [TestMethod]
        public void FirstTimeRunLogStatusRepoAndGetDataTest()
        {
            ILogStatusRepository tmpRepo = new LogStatusRepository();
            tmpRepo.Configuration.LogFolder = Path.Combine(Path.GetTempPath(), "LogStatusTempLog");
            TempLogFolder(_logStatusRepo, tmpRepo);
            
            Stopwatch thisTimer = Stopwatch.StartNew();
            LogStatusNodes logStatusNodes = _logStatusRepo.GetAllLogStatusNodes();
            Assert.AreNotEqual(0, logStatusNodes.Count);

            thisTimer.Stop();
            Console.WriteLine("Span Time: {0}", thisTimer.Elapsed.ToFriendlyDisplay());
            //Delete Tmp Log Folder
            Directory.Delete(tmpRepo.Configuration.LogFolder, true);

        }

        private void TempLogFolder(ILogStatusRepository logStatusRepo, ILogStatusRepository tmpRepo)
        {
            Directory.CreateDirectory(tmpRepo.Configuration.LogFolder);

            //            Copy all Log
            foreach (var logFileIndex in logStatusRepo.Configuration.GetIndexFile())
            {
                var tmpLog = Path.Combine(tmpRepo.Configuration.LogFolder,
                    Path.GetFileName(logFileIndex.FileName));
                File.Copy(logFileIndex.CurrentFileName, tmpLog, true);
            }
        }

        private void ResetLogFolder(ILogStatusRepository logstatusRepository)
        {
            foreach (var logFileIndex in logstatusRepository.Configuration.GetIndexFile())
            {
                Console.WriteLine("Restore File: " + logFileIndex.FileName);
                logstatusRepository.Configuration.LogFileProcess(logFileIndex.CurrentFileName, LogProcessState.Add);
            }
            Console.WriteLine("Delete Cache Folder: " + logstatusRepository.Configuration.CacheFolder);
            Directory.Delete(logstatusRepository.Configuration.CacheFolder, true);
            Console.WriteLine("Delete History Folder: " + logstatusRepository.Configuration.HistoryFolder); 
            Directory.Delete(logstatusRepository.Configuration.HistoryFolder, true);
            Console.WriteLine("Delete BackupFolder Folder: " + logstatusRepository.Configuration.BackupFolder); 
            Directory.Delete(logstatusRepository.Configuration.BackupFolder, true);
            Console.WriteLine("Delete index Folder: " + logstatusRepository.Configuration.LogFolder + "/.index" ); 
            Directory.Delete(logstatusRepository.Configuration.LogFolder + "/.index", true);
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
        [TestCategory("LogStatus.Repo.Update")]
        public void UpdateLogStatusRawLogTest()
        {
            _logStatusRepo.UpdateRawLog();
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