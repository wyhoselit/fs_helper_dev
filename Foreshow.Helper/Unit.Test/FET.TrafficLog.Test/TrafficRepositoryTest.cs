using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime;
using System.Threading.Tasks;
using Foreshow.Helper;
using Foreshow.Helper.FET;
using Foreshow.Helper.FET.Model;
using Foreshow.Helper.Model;
using Foreshow.Helper.Windows;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FET.TrafficLog.Test
{
    /// <summary>
    ///     Class TrafficRepoTest.
    /// </summary>
    [TestClass]
    public class TrafficRepositoryTest
    {
        private static readonly LogFileConfiguration CONFIG = new LogFileConfiguration
        {
            LogFolder = @"SampleLog\Traffic"
        };

        /// <summary>
        ///     The _traffic repo we call in this class.
        /// </summary>
        private readonly ITrafficRepository _trafficRepo = new TrafficRepository(CONFIG);



        [TestMethod]
        [TestCategory("Traffic.Repo.Empty")]
        public void ItShouldEmptyWhenNoLogFolder()
        {
            //own Repo
            ITrafficRepository trafficEmptyRepo = new TrafficRepository();

            trafficEmptyRepo.Configuration.LogFolder = @"NoLogFolder";
            Console.WriteLine("{0} Directory exist? : {1}"
                , trafficEmptyRepo.Configuration.LogFolder
                , Directory.Exists(trafficEmptyRepo.Configuration.LogFolder));
            TrafficNode trafficNode = trafficEmptyRepo.GetTrafficNodeSingle("FKHPE.JRT001_If<13>");
            Assert.AreNotEqual("FKHPE.JRT001_If<13>", trafficNode.NetworkNodeId);

            Console.WriteLine("Nodes Raw: {0}", trafficNode.ToJson(JsonFormatting.Indented));

            //Delete All
            Directory.Delete(trafficEmptyRepo.Configuration.LogFolder, true);

            Assert.AreEqual(false, Directory.Exists(trafficEmptyRepo.Configuration.LogFolder));

        }

        [TestMethod]
        [TestCategory("Traffic.Repo.Empty")]
        public void ItShouldEmptyWhenNoDataAndLogFileInLogFolder()
        {
            //own Repo
            ITrafficRepository trafficEmptyRepo = new TrafficRepository();

            trafficEmptyRepo.Configuration.LogFileFilter = ".wrong".Split().ToList();
            TrafficNode trafficNode = trafficEmptyRepo.GetTrafficNodeSingle("FKHPE.JRT001_If<13>");
            Assert.AreNotEqual("FKHPE.JRT001_If<13>", trafficNode.NetworkNodeId);

            Console.WriteLine("Nodes Raw: {0}", trafficNode.ToJson(JsonFormatting.Indented));
            Directory.Delete(trafficEmptyRepo.Configuration.LogFolder, true);
        }


    }
}