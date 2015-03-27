using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using Foreshow.Helper.FET;
using Foreshow.Helper.FET.Helpers;
using Foreshow.Helper.FET.Model;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FET.TrafficLog.Test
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


        [TestMethod]
        [TestCategory("LogStatus.Repo.Raw")]
        public void GetAllLogStatusNodesAllTest()
        {
            LogStatusNodes logStatusNodes = _logStatusRepo.GetAllLogStatusNodes();
            Assert.AreNotEqual(0, logStatusNodes.Count);
            Console.WriteLine("Number of Raw Log: {0}", logStatusNodes.Count);
            logStatusNodes.PrintLogStatusNode();
        }

        [TestMethod]
        [TestCategory("LogStatus.Repo.Raw")]
        public void GetAllLogStatusNodesFilterTest()
        {
            var filter = new LogStatusFilter
            {
                LogType = "T.T",
                HostName = "APAU00051 APCH00096 G0085-AAR-E01"
            };
            LogStatusNodes logStatusNodes = _logStatusRepo.GetAllLogStatusNodes(filter);
            Assert.AreNotEqual(0, logStatusNodes.Count);
            Console.WriteLine("Number of Raw Log: {0}",logStatusNodes.Count);
            Console.WriteLine("Filter:\n {0}", filter.ToString());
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
            Console.WriteLine("Number of Raw Log: {0}", logStatusNodes.Count);
            Console.WriteLine("Filter:\n {0}", filter.ToString());
            logStatusNodes.PrintLogStatusNode();
        }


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
            Console.WriteLine("Span Time: {0} s", thisTimer.Elapsed.TotalSeconds);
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
