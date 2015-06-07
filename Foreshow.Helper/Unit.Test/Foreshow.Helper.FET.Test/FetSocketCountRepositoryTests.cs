#region

using System;
using System.Linq;
using Foreshow.Helper.FET.Model;
using Foreshow.Helper.Model;
using Microsoft.VisualStudio.TestTools.UnitTesting;

#endregion

namespace Foreshow.Helper.FET.Tests
{
    [TestClass]
    public class FetSocketCountRepositoryTests
    {
        /// <summary>
        ///     The _traffic repo we call in this class.
        /// </summary>
        private readonly IFetSocketCountRepository _fetSocketCountRepo = new FetSocketCountRepository(GetConfig());

        private static LogFileConfiguration GetConfig()
        {
            return new LogFileConfiguration
            {
                LogFolder = @"SampleLog\FetSocketCount",
                LogFileFilter = ".log".Split(',').ToList(),
                Delimiter = ";",
                HasHeaderRecord = false,
                CachePeriod = TimeSpan.FromMinutes(30)
            };
        }


        [TestCategory("SocketCount.Repo.Test")]
        [TestMethod]
        public void GetAllSocketCountsTest()
        {
            _fetSocketCountRepo.UpdateRawLog();
            var socketCounts = _fetSocketCountRepo.GetAllFetSocketCounts();
            Assert.AreNotEqual(0, socketCounts.Count);
            Console.WriteLine(socketCounts.Count);
            Console.WriteLine(socketCounts.ToJson(JsonFormatting.Indented));
            Console.WriteLine(socketCounts.ToDelimitedString(
                x => x.Initial + ';' + x.TimeStamp
                ));
        }

        [TestCategory("SocketCount.Group.Test")]
        [TestMethod]
        public void GetInitialColGroupTest()
        {
            var countGroups = _fetSocketCountRepo.GetInitialColGroup();
            foreach (var fetSocketCountGroupView in countGroups)
            {
                Console.WriteLine("Initial: "+ fetSocketCountGroupView.Initial);
                Console.WriteLine("Col1: "+ fetSocketCountGroupView.Col1);
                Console.WriteLine("Count: " + fetSocketCountGroupView.Count);
                Console.WriteLine("Last: \n");
                Console.WriteLine(fetSocketCountGroupView.GetLastSocketCount.ToString());
                Console.WriteLine("=============");
            }
        }
    }
}