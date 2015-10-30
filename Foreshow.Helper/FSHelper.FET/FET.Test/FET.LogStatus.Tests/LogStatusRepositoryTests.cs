// --------------------------------------------------------------------------------------------------------------------
// <copyright file="LogStatusRepositoryTests.cs" company="">
//   
// </copyright>
// <summary>
//   The log status repository tests.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace FET.TrafficLog.Test
{
    #region

    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.IO;
    using System.Linq;

    using Foreshow.Helper.FET;
    using Foreshow.Helper.FET.Helpers;
    using Foreshow.Helper.FET.Model;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    #endregion

    /// <summary>
    /// The log status repository tests.
    /// </summary>
    [TestClass]
    public class LogStatusRepositoryTests
    {
        /// <summary>
        ///     The _log status repo that we call in this class.
        /// </summary>
        private readonly LogStatusRepository _logStatusRepo = new LogStatusRepository(GetConfig());

        /// <summary>
        /// The get config.
        /// </summary>
        /// <returns>
        /// The <see cref="LogFileConfiguration"/>.
        /// </returns>
        private static LogFileConfiguration GetConfig()
        {
            return new LogFileConfiguration
                       {
                           LogFolder = @"SampleLog\LogStatus", 
                           LogFormatType = LogFormatType.Overwrite
                       };
        }

        /// <summary>
        /// The get all log status nodes all test.
        /// </summary>
        [TestMethod]
        [TestCategory("LogStatus.Repo.Raw")]
        public void GetAllLogStatusNodesAllTest()
        {
            var logStatusNodes = _logStatusRepo.GetAllLogStatusNodes();
            Assert.AreNotEqual(0, logStatusNodes.Count);
            Console.WriteLine("Number of Raw Log: {0}", logStatusNodes.Count);
            logStatusNodes.PrintLogStatusNode();
        }

        /// <summary>
        /// The get all log status nodes filter test.
        /// </summary>
        [TestMethod]
        [TestCategory("LogStatus.Repo.Raw")]
        public void GetAllLogStatusNodesFilterTest()
        {
            var filter = new LogStatusFilter { LogType = "T.T", HostName = "APAU00051 APCH00096 G0085-AAR-E01" };
            var logStatusNodes = _logStatusRepo.GetAllLogStatusNodes(filter);
            Assert.AreNotEqual(0, logStatusNodes.Count);
            Console.WriteLine("Number of Raw Log: {0}", logStatusNodes.Count);
            Console.WriteLine("Filter:\n {0}", filter);
            logStatusNodes.PrintLogStatusNode();
        }

        /// <summary>
        /// The get all log status nodes d 2 multi filter test.
        /// </summary>
        [TestMethod]
        [TestCategory("LogStatus.Repo.Raw")]
        public void GetAllLogStatusNodesD2MultiFilterTest()
        {
            var filter = new LogStatusFilter { Description2 = "CLASS01|NOI&NOR", SplitBy = "|" };
            var logStatusNodes = _logStatusRepo.GetAllLogStatusNodes(filter);
            Assert.AreNotEqual(0, logStatusNodes.Count);
            Console.WriteLine("Number of Raw Log: {0}", logStatusNodes.Count);
            Console.WriteLine("Filter:\n {0}", filter);
            logStatusNodes.PrintLogStatusNode();
        }

        /// <summary>
        /// The get all log status nodes filter empty when not found test.
        /// </summary>
        [TestMethod]
        [TestCategory("LogStatus.Repo.Raw")]
        public void GetAllLogStatusNodesFilterEmptyWhenNotFoundTest()
        {
            var filter = new LogStatusFilter { LogType = "NA" };
            var logStatusNodes = _logStatusRepo.GetAllLogStatusNodes(filter);
            Assert.AreEqual(0, logStatusNodes.Count);
            Console.WriteLine("Number of Raw Log: {0}", logStatusNodes.Count);
            Console.WriteLine("Filter:\n {0}", filter);
            logStatusNodes.PrintLogStatusNode();
        }

        /// <summary>
        /// The first time run log status repo and get data test.
        /// </summary>
        [TestCategory("LogStatus.Repo.FirstTime")]
        [TestMethod]
        public void FirstTimeRunLogStatusRepoAndGetDataTest()
        {
            ILogStatusRepository tmpRepo = new LogStatusRepository();
            tmpRepo.Configuration.LogFolder = Path.Combine(Path.GetTempPath(), "LogStatusTempLog");
            TempLogFolder(_logStatusRepo, tmpRepo);

            var thisTimer = Stopwatch.StartNew();
            var logStatusNodes = _logStatusRepo.GetAllLogStatusNodes();
            Assert.AreNotEqual(0, logStatusNodes.Count);

            thisTimer.Stop();
            Console.WriteLine("Span Time: {0} s", thisTimer.Elapsed.TotalSeconds);

            // Delete Tmp Log Folder
            Directory.Delete(tmpRepo.Configuration.LogFolder, true);
        }

        /// <summary>
        /// The temp log folder.
        /// </summary>
        /// <param name="logStatusRepo">
        /// The log status repo.
        /// </param>
        /// <param name="tmpRepo">
        /// The tmp repo.
        /// </param>
        private void TempLogFolder(ILogStatusRepository logStatusRepo, ILogStatusRepository tmpRepo)
        {
            Directory.CreateDirectory(tmpRepo.Configuration.LogFolder);

            // Copy all Log
            foreach (var logFileIndex in logStatusRepo.Configuration.GetIndexFile())
            {
                var tmpLog = Path.Combine(tmpRepo.Configuration.LogFolder, Path.GetFileName(logFileIndex.FileName));
                File.Copy(logFileIndex.CurrentFileName, tmpLog, true);
            }
        }

        /// <summary>
        /// The update log status raw log test.
        /// </summary>
        [TestMethod]
        [TestCategory("LogStatus.Repo.Update")]
        public void UpdateLogStatusRawLogTest()
        {
            _logStatusRepo.Configuration.LogFolder = @"D:\FET\LogStatus";
            _logStatusRepo.UpdateRawLog();
        }
    }

    /// <summary>
    /// The print extensions log status.
    /// </summary>
    public static class PrintExtensionsLogStatus
    {
        /// <summary>
        /// The print log status node.
        /// </summary>
        /// <param name="logStatusNodes">
        /// The log status nodes.
        /// </param>
        /// <param name="title">
        /// The title.
        /// </param>
        /// <param name="limit">
        /// The limit.
        /// </param>
        public static void PrintLogStatusNode(
            this IEnumerable<LogStatusNode> logStatusNodes, 
            string title = "", 
            int limit = 5)
        {
            if (string.Equals(title, string.Empty))
            {
                Console.WriteLine(title);
            }

            Console.WriteLine("=== === === === === === === === " + "\n\n");
            foreach (var logStatusNode in logStatusNodes.Take(limit))
            {
                Console.WriteLine(logStatusNode.Information);

                // Console.WriteLine(logStatusNode.ToString());
            }

            Console.WriteLine("  =====    =====    =====    =====  " + "\n\n");
        }
    }

    /// <summary>
    /// The print extensions log status group.
    /// </summary>
    public static class PrintExtensionsLogStatusGroup
    {
        /// <summary>
        /// The print log status group.
        /// </summary>
        /// <param name="groupViews">
        /// The group views.
        /// </param>
        /// <param name="title">
        /// The title.
        /// </param>
        /// <param name="limit">
        /// The limit.
        /// </param>
        public static void PrintLogStatusGroup(
            this IEnumerable<LogStatusGroupView> groupViews, 
            string title = "", 
            int limit = 5)
        {
            if (string.Equals(title, string.Empty))
            {
                Console.WriteLine(title);
            }

            Console.WriteLine("=== === === === === === === === " + "\n\n");
            foreach (var groupView in groupViews.Take(limit))
            {
                Console.WriteLine(groupView.Information);
            }

            Console.WriteLine("  =====    =====    =====    =====  " + "\n\n");
        }
    }
}