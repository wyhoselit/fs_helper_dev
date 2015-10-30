// --------------------------------------------------------------------------------------------------------------------
// <copyright file="LogStatusGroupTests.cs" company="">
//   
// </copyright>
// <summary>
//   The log status group tests.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace FET.LogStatus.Test
{
    #region

    using System;
    using System.Collections.Generic;
    using System.Linq;

    using Foreshow.Helper.FET;
    using Foreshow.Helper.FET.Model;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    #endregion

    /// <summary>
    /// The log status group tests.
    /// </summary>
    [TestClass]
    public class LogStatusGroupTests
    {
        /// <summary>
        ///     The _traffic repo we call in this class.
        /// </summary>
        private readonly LogStatusRepository _logStatusRepo =
            new LogStatusRepository(LogFileConfiguration.LogFolderSet(@"SampleLog\LogStatus"));

        /// <summary>
        /// The get type group all test.
        /// </summary>
        [TestMethod]
        public void GetTypeGroupAllTest()
        {
            var groupView = _logStatusRepo.GetTypeGroup();
            Assert.AreNotEqual(0, groupView.Count);
            groupView.PrintLogStatusGroup();
        }

        /// <summary>
        /// The get type group filter test.
        /// </summary>
        [TestMethod]
        public void GetTypeGroupFilterTest()
        {
            var filter = new LogStatusFilter { LogType = "Syslog" };
            var groupView = _logStatusRepo.GetTypeGroup(filter);
            Assert.AreNotEqual(0, groupView.Count);
            groupView.PrintLogStatusGroup();
        }

        /// <summary>
        /// The get type group filter empty when not found test.
        /// </summary>
        [TestMethod]
        public void GetTypeGroupFilterEmptyWhenNotFoundTest()
        {
            var filter = new LogStatusFilter { LogType = "Syslog1" };
            var groupView = _logStatusRepo.GetTypeGroup(filter);
            Assert.AreEqual(0, groupView.Count);
            groupView.PrintLogStatusGroup();
        }

        /// <summary>
        /// The get type status group all test.
        /// </summary>
        [TestMethod]
        public void GetTypeStatusGroupAllTest()
        {
            var groupView = _logStatusRepo.GetTypeStatusGroup();
            Assert.AreNotEqual(0, groupView.Count);
            groupView.PrintLogStatusGroup();
        }

        /// <summary>
        /// The get type status group filter test.
        /// </summary>
        [TestMethod]
        public void GetTypeStatusGroupFilterTest()
        {
            var filter = new LogStatusFilter { LogType = "Syslog" };
            var groupView = _logStatusRepo.GetTypeStatusGroup(filter);
            Assert.AreNotEqual(0, groupView.Count);
            groupView.PrintLogStatusGroup();
        }

        /// <summary>
        /// The get type status group empty when not found test.
        /// </summary>
        [TestMethod]
        public void GetTypeStatusGroupEmptyWhenNotFoundTest()
        {
            var filter = new LogStatusFilter { LogType = "Syslog1" };
            var groupView = _logStatusRepo.GetTypeStatusGroup(filter);
            Assert.AreEqual(0, groupView.Count);
            groupView.PrintLogStatusGroup();
        }

        /// <summary>
        /// The get type description 2 group all test.
        /// </summary>
        [TestMethod]
        public void GetTypeDescription2GroupAllTest()
        {
            var groupView = _logStatusRepo.GetTypeDescription2Group();
            Assert.AreNotEqual(0, groupView.Count);
            groupView.PrintLogStatusGroup();
        }

        /// <summary>
        /// The get type description 2 group filter test.
        /// </summary>
        [TestMethod]
        public void GetTypeDescription2GroupFilterTest()
        {
            var filter = new LogStatusFilter { LogType = "T.T" };
            var groupView = _logStatusRepo.GetTypeDescription2Group(filter);
            Assert.AreNotEqual(0, groupView.Count);
            groupView.PrintLogStatusGroup();
        }

        /// <summary>
        /// The get type description 2 group empty when not found test.
        /// </summary>
        [TestMethod]
        public void GetTypeDescription2GroupEmptyWhenNotFoundTest()
        {
            var filter = new LogStatusFilter { LogType = "Syslog1" };
            var groupView = _logStatusRepo.GetTypeDescription2Group(filter);
            Assert.AreEqual(0, groupView.Count);
            groupView.PrintLogStatusGroup();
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