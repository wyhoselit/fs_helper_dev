using System;
using System.IO;
using Foreshow.Helper;
using FsWeb.RepositoryTests.JsonCheck;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FsWeb.RepositoryTests.JsonToCsv
{
    [TestClass]
    public class TWMJsonTests
    {
        [TestMethod]
        public void SaveToCsv()
        {
            var baseFolder = @"E:\Temp\TWM";
            
            SaveRawToCsv( Path.Combine(baseFolder, "Host.json"));
            SaveRawToCsv(Path.Combine(baseFolder, "service.json"));
            SaveRawToCsv(Path.Combine(baseFolder, "Port.json"));
            SaveRawToCsv(Path.Combine(baseFolder, "Process.json"));
            SaveRawToCsv(Path.Combine(baseFolder, "URL.json"));
            SaveRawToCsv(Path.Combine(baseFolder, "DB.json"));
        }


        public void SaveRawToCsv(string rawPath)
        {
            
           var rawData =  rawPath.ReadJsonFile<topNstateAnalysisViewRaw>();

           Assert.AreNotEqual(rawData, null);
            var logData = "{0}|{1}|{2}|{3}|{4}|{5}|{6}|{7}\n"
                    .FormatString(
                    "hostAlias",
                    "host",
                    "hostPath",
                    "displayName",
                    "description",
                    "fullName",
                    "monitorName",
                    "sourceConnector"); 
            
			//"description": "Microsoft.SystemCenter.HealthService.ComputerDown;Computer Not Reachable",
			//"displayName": "HVH041.aps3.net",
			//"fullName": "Microsoft.SystemCenter.HealthServiceWatcher:Microsoft.SystemCenter.AgentWatchersGroup;ddbe1546-b5f4-24e5-55c7-0830021afa5e",
			//"group": "All Operations Manager Objects Group",
			//"host": "HVH041.aps3.net",
			//"hostAlias": "HVH041",
			//"hostPath": "Microsoft.SystemCenter.AgentWatchersGroup",
			
			//"monitorName": "Computer Not Reachable",
			
			//"sourceConnector": "ScomRepo.172.17.33.54,14445.OperationsManager_APS3.OpsMgr_DBreader",

            foreach (var topnarray in rawData.value.topNArray)
            {
                logData= logData.Add("{0}|{1}|{2}|{3}|{4}|{5}|{6}|{7}"
                    .FormatString(
                    topnarray.hostAlias,
                    topnarray.host, 
                    topnarray.hostPath,
                    topnarray.displayName,
                    topnarray.description,
                    topnarray.fullName,
                    topnarray.monitorName, 
                    topnarray.sourceConnector));
                
            }
            var save=  logData.SaveToFile(rawPath + ".csv");
            Assert.AreNotEqual(save.Status, false, save.Message);
            
            Console.WriteLine(save.Message);
        }
        
    }
}
