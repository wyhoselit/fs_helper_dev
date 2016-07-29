using System;
using System.IO;
using Foreshow.Helper;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FsWeb.RepositoryTests.JsonCheck
{
    [TestClass]
    public class TWMJsonTests
    {
        [TestMethod]
        public void HostRawCheckTest()
        {
            var rawPath = @"E:\Projects\FSWebApp.Releases\FSDashboard\twm-dashboard\Debugs\topNstateAnalysisView-host_Pagesize=700.json";

           var rawData =  rawPath.ReadJsonFile<topNstateAnalysisViewRaw>();

           Assert.AreNotEqual(rawData, null);
            var logData = string.Empty;
            foreach (var topnarray in rawData.value.topNArray)
            {
                logData= logData.Add("{0},{1},{2},{3}"
                    .FormatString( 
                    topnarray.host, 
                    topnarray.monitorName, 
                    topnarray.fullName,
                    topnarray.sourceConnector));
                
            }
            var save=  logData.SaveToFile(rawPath + ".csv");
            Assert.AreNotEqual(save.Status, false, save.Message);
            
            Console.WriteLine(save.Message);
        }

        [TestMethod]
        public void SQLDBRawCheckTest()
        {
            var rawPath = @"E:\Projects\FSWebApp.Releases\FSDashboard\twm-dashboard\Debugs\topNstateAnalysisViewDBII_Page=700.json";

            var rawData = rawPath.ReadJsonFile<topNstateAnalysisViewRaw>();

            Assert.AreNotEqual(rawData, null);
            var logData = string.Empty;
            foreach (var topnarray in rawData.value.topNArray)
            {
                logData = logData.Add("{0},{1},{2},{3}"
                   .FormatString(
                   topnarray.hostPath,
                   topnarray.displayName,
                   topnarray.fullName,
                   topnarray.sourceConnector));

            }
            var save = logData.SaveToFile(rawPath + ".csv");
            Assert.AreNotEqual(save.Status, false, save.Message);

            Console.WriteLine(save.Message);
        }
    }
}
