using System;
using System.Collections.Generic;
using System.Linq;
using Foreshow.Helper.FET;
using Foreshow.Helper.FET.Model;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FET.LogStatus.Test
{
    [TestClass]
    public class LogStatusGroupTests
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
