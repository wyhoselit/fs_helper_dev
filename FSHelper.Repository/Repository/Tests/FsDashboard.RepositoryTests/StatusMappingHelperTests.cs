// --------------------------------------------------------------------------------------------------------------------
// <copyright file="StatusMappingHelperTests.cs" company="">
//   
// </copyright>
// <summary>
//   The status mapping helper tests.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace FsDashboard.Repository.Helper.Tests
{
    #region

    using System;
    using System.Collections.Generic;
    using System.Configuration;
    using System.IO;
    using System.Linq;
    using System.Security.Policy;
    using System.Text;

    using Foreshow.Helper;
    using Foreshow.Helper.Model;

    using FsDashboard.Model;

    using FSHelper.Nagios.Model;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    #endregion

    /// <summary>
    /// The status mapping helper tests.
    /// </summary>
    [TestClass]
    public class StatusMappingHelperTests
    {
        [TestMethod]
        public void TstarTelSummaryServiceViewMappingCreate()
        {
            var assetPath = "Objects/User View/NagiosData/SummaryView/";
            string thisAsset;
            string query;
            var saveFolder = @"E:\Projects\FSDashboard\TStarTelDashboard\Mapping";
                
            query = "?title=eStore Service" 
                + "&group=estore" 
                + "&HostAlias=VMA VMF";
            thisAsset = "eStoreSummary";
            
            this.TStarTelSummary(assetPath, thisAsset, query, saveFolder);

            query = "?title=XWS Service"
                            + "&group=xws";
            thisAsset = "XWSSummary";

            this.TStarTelSummary(assetPath, thisAsset, query, saveFolder);

            query = "?title=TS Service"
                                + "&group=ts";
            thisAsset = "TSSummary";

            this.TStarTelSummary(assetPath, thisAsset, query, saveFolder);

            query = "?title=POS/FOS Service"
                                + "&group=pos";
            thisAsset = "PosFosSummary";

            this.TStarTelSummary(assetPath, thisAsset, query, saveFolder);

        }

        private void TStarTelSummary(string assetPath, string thisAsset, string query, string saveFolder)
        {
            List<StatusDataMappingFormat> dataMappingList = new List<StatusDataMappingFormat>();

            string serverPath;
            string dpPath;
            StatusDataMappingFormat mapping;
            serverPath = Path.Combine(assetPath, thisAsset+ "/Title/Value");
            dpPath = Path.Combine("/HealthState/TopNStateView/", "Title.Value");
            mapping = new StatusDataMappingFormat();
            mapping.ServerItemBrowsePath = serverPath;
            mapping.DataProviderBrowsePath = dpPath + query + "&servicename=url java jboss sql";
            dataMappingList.Add(mapping);

            serverPath = Path.Combine(assetPath, thisAsset + "/Top[0]AlertLevel/Value");
            dpPath = Path.Combine("/HealthState/TopNStateView/", "AlertState.Value");
            mapping = new StatusDataMappingFormat();
            mapping.ServerItemBrowsePath = serverPath;
            mapping.DataProviderBrowsePath = dpPath + query + "&servicename=url java jboss sql";
            dataMappingList.Add(mapping);

            serverPath = Path.Combine(assetPath, thisAsset + "/Top[0]AlertLevel/Description");
            dpPath = Path.Combine("/HealthState/TopNStateView/", "AlertStateColor.Value");
            mapping = new StatusDataMappingFormat();
            mapping.ServerItemBrowsePath = serverPath;
            mapping.DataProviderBrowsePath = dpPath + query + "&servicename=url java jboss sql";
            dataMappingList.Add(mapping);

            serverPath = Path.Combine(assetPath, thisAsset + "/Top[1]Value/Value");
            dpPath = Path.Combine("/Performance/TStarTelPerf/", "TotalAvgCpu.Value");
            mapping = new StatusDataMappingFormat();
            mapping.ServerItemBrowsePath = serverPath;
            mapping.DataProviderBrowsePath = dpPath + query + "&servicename=cpu";
            dataMappingList.Add(mapping);

            serverPath = Path.Combine(assetPath, thisAsset + "/Top[2]Value/Value");
            dpPath = Path.Combine("/Performance/TStarTelPerf/", "TotalAvgDisk.Value");
            mapping = new StatusDataMappingFormat();
            mapping.ServerItemBrowsePath = serverPath;
            mapping.DataProviderBrowsePath = dpPath + query + "&servicename=disk";
            dataMappingList.Add(mapping);

            serverPath = Path.Combine(assetPath, thisAsset + "/Top[2]Value/DisplayName");
            dpPath = Path.Combine("/Performance/TStarTelPerf/", "TotalAvgDisk.DisplayName");
            mapping = new StatusDataMappingFormat();
            mapping.ServerItemBrowsePath = serverPath;
            mapping.DataProviderBrowsePath = dpPath + query + "&servicename=disk";
            dataMappingList.Add(mapping);

            serverPath = Path.Combine(assetPath, thisAsset + "/Top[3]Value/Value");
            dpPath = Path.Combine("/Performance/TStarTelPerf/", "TotalAvgMemory.Value");
            mapping = new StatusDataMappingFormat();
            mapping.ServerItemBrowsePath = serverPath;
            mapping.DataProviderBrowsePath = dpPath + query + "&servicename=memory";
            dataMappingList.Add(mapping);

            serverPath = Path.Combine(assetPath, thisAsset + "/Top[4]AlertLevel/Value");
            dpPath = Path.Combine("/HealthState/TopNStateView/", "AlertState.Value");
            mapping = new StatusDataMappingFormat();
            mapping.ServerItemBrowsePath = serverPath;
            mapping.DataProviderBrowsePath = dpPath + query + "&servicename=url";
            dataMappingList.Add(mapping);

            serverPath = Path.Combine(assetPath, thisAsset + "/Top[4]AlertLevel/Description");
            dpPath = Path.Combine("/HealthState/TopNStateView/", "AlertStateColor.Value");
            mapping = new StatusDataMappingFormat();
            mapping.ServerItemBrowsePath = serverPath;
            mapping.DataProviderBrowsePath = dpPath + query + "&servicename=url";
            dataMappingList.Add(mapping);

            serverPath = Path.Combine(assetPath, thisAsset + "/Top[5]AlertLevel/Value");
            dpPath = Path.Combine("/HealthState/TopNStateView/", "AlertState.Value");
            mapping = new StatusDataMappingFormat();
            mapping.ServerItemBrowsePath = serverPath;
            mapping.DataProviderBrowsePath = dpPath + query + "&servicename=j";
            dataMappingList.Add(mapping);

            serverPath = Path.Combine(assetPath, thisAsset + "/Top[5]AlertLevel/Description");
            dpPath = Path.Combine("/HealthState/TopNStateView/", "AlertStateColor.Value");
            mapping = new StatusDataMappingFormat();
            mapping.ServerItemBrowsePath = serverPath;
            mapping.DataProviderBrowsePath = dpPath + query + "&servicename=java jboss";
            dataMappingList.Add(mapping);

            serverPath = Path.Combine(assetPath, thisAsset + "/Top[6]AlertLevel/Value");
            dpPath = Path.Combine("/HealthState/TopNStateView/", "AlertState.Value");
            mapping = new StatusDataMappingFormat();
            mapping.ServerItemBrowsePath = serverPath;
            mapping.DataProviderBrowsePath = dpPath + query + "&servicename=sql";
            dataMappingList.Add(mapping);

            serverPath = Path.Combine(assetPath, thisAsset + "/Top[6]AlertLevel/Description");
            dpPath = Path.Combine("/HealthState/TopNStateView/", "AlertStateColor.Value");
            mapping = new StatusDataMappingFormat();
            mapping.ServerItemBrowsePath = serverPath;
            mapping.DataProviderBrowsePath = dpPath + query + "&servicename=sql";
            dataMappingList.Add(mapping);

            this.CheckMappingData(dataMappingList, Path.Combine(saveFolder, thisAsset+ ".sample.csv"));
            this.SavetoFile(Path.Combine(saveFolder, thisAsset +".csv"), dataMappingList.ToCsvFormat());
        }

        [TestMethod]
        public void TopNHealthStateGroupAnalysisViewMappingCreate()
        {
            var rawData = new TopNHealthStateGroupAnalysisView();
            //fos URL_check URL Status
            var assetPath = "Objects/User View/NagiosData";
            var saveFolder = @"E:\Projects\FSDashboard\TStarTelDashboard\Mapping";
            var helper = new StatusMappingHelper();
            var mapping = helper.TopNHealthStateGroupAnalysisViewMapping(
                assetPath + "/TopNAnalysisGroup/POSFOXService/",
                query: "?title=POS/FOS Service"
                       + "&servicename=url" 
                       + "&group=pos" 
                       + "&replace=fos.*URL Status=F|pos.*URL Status=P",
                top: 4,
                group: 2);
            Assert.AreEqual(true, mapping.Any());
            Assert.AreNotEqual(0, mapping.Count);

            CheckMappingData(mapping, Path.Combine(saveFolder,"postMapping.sample.csv"));
            //Console.WriteLine(mapping);
            
            //var rawData = dashboardRepo.GetTopNHealthStateGroupAnalysisView(mapping.First().DataProviderBrowsePath);
            //Console.WriteLine(rawData);

            SavetoFile(Path.Combine(saveFolder, "posMapping.csv"), mapping.ToCsvFormat());

            //"estore_URL URL Status","RuleName": "java", "RuleName": "jboss" URL_estoread_ URL Status
            mapping = helper.TopNHealthStateGroupAnalysisViewMapping(
                assetPath + "/TopNAnalysisGroup/eStoreMainService/",
                query:
                    "?title=eStore 主系統"
                    + "&servicename=url j sql"
                    + "&group=estore"
                    + "&HostAlias=VMA VMF"
                    + "&replace=(vma02[4-5])=$1(後台)|(vma02[1-3])=$1(前台)|(vma03[3-5])=$1(前台)|(vma045)=$1(Batch)|(vmf00[1-2])=$1(DB)|.*URL.*Status=U|java=P|jboss=P|sql=S",
                top: 13,
                group: 2);
            Assert.AreEqual(true, mapping.Any());
            Assert.AreNotEqual(0, mapping.Count);

            //Console.WriteLine(mapping);
            CheckMappingData(mapping, Path.Combine(saveFolder, "eStoreMainServiceMapping.sample.csv"));
            SavetoFile(Path.Combine(saveFolder, "eStoreMainServiceMapping.csv"), mapping.ToCsvFormat());

            //rawData = dashboardRepo.GetTopNHealthStateGroupAnalysisView(mapping.First().DataProviderBrowsePath);
            //Console.WriteLine(rawData);

        }

        /// <summary>
        /// The top n health state analysis view mapping test.
        /// </summary>
        [TestMethod]
        public void TopNHealthStateAnalysisViewMappingCreate()
        {
            var assetPath = "Objects/User View/NagiosData";
            var saveFolder = @"E:\Projects\FSDashboard\TStarTelDashboard\Mapping";
            var helper = new StatusMappingHelper();
            var mapping = helper.TopNHealthStateAnalysisViewMapping(
                assetPath + "/TopNAnalysis/XWSService/", 
                query: "?title=XWS Service" 
                + "&servicename=Url" 
                + "&group=xws" 
                + "&replace=VMC(.*)P=$1", 
                top: 12);
            Assert.AreNotEqual(0, mapping.Count);
            CheckMappingData(mapping, Path.Combine(saveFolder, "xwsMapping.sample.csv"));

            // Console.WriteLine(mapping);
            SavetoFile(Path.Combine(saveFolder, "xwsMapping.csv"), mapping.ToCsvFormat());

            mapping = helper.TopNHealthStateAnalysisViewMapping(
                assetPath + "/TopNAnalysis/TSService/", 
                query: "?title=TS Service" 
                + "&servicename=Url" 
                + "&group=ts"
                 + "&replace=.*url.*=U", 
                top: 5);

            // Console.WriteLine(mapping);
            CheckMappingData(mapping, Path.Combine(saveFolder, "tsMapping.sample.csv"));
            SavetoFile(Path.Combine(saveFolder, "tsMapping.csv"), mapping.ToCsvFormat());

            mapping = helper.TopNHealthStateAnalysisViewMapping(
                assetPath + "/TopNAnalysis/DBStatus/", 
                query: "?title=DB Status"
                       + "&servicename=check"
                       + "&group=oracle"
                       + "&HostAlias=mvnc07p mvnc06p mvnc12p"
                       + "&replace=mvn.*12p=TS|mvn.*07p=XWS|mvn.*06p=POS|.*check.*=P", 
                top: 3);
 
            // Console.WriteLine(mapping);
            CheckMappingData(mapping, Path.Combine(saveFolder, "dbMapping.sample.csv"));
            SavetoFile(Path.Combine(saveFolder, "dbMapping.csv"), mapping.ToCsvFormat());

            mapping = helper.TopNHealthStateAnalysisViewMapping(
                assetPath + "/TopNAnalysis/eStoreLink/",
                query: "?title=eStore 週邊介接系統" 
                + "&servicename=check url" 
                + "&group=estore" 
                + "&HostAlias=e_"
                + "&replace=estore_(.*)=e_$1|.*URL Status=U|check.*=P", 
                top: 15);

            // Console.WriteLine(mapping);
            CheckMappingData(mapping, Path.Combine(saveFolder, "estoreLinkMapping.sample.csv"));
            SavetoFile(Path.Combine(saveFolder, "estoreLinkMapping.csv"), mapping.ToCsvFormat());

            //var rawData = dashboardRepo.GetTopNHealthStateAnalysisView(mapping.First().DataProviderBrowsePath);
            //Console.WriteLine(rawData);
        }

        /// <summary>
        /// The check mapping data.
        /// </summary>
        /// <param name="mapping">
        /// The mapping.
        /// </param>
        private void CheckMappingData(List<StatusDataMappingFormat> mapping, string savePath="")
        {

            var fine = "";
            var problem = "";
            foreach (var dataMapping in mapping)
            {
                var thisVal = dashboardRepo.GetDashboardDataItem(dataMapping.DataProviderBrowsePath);
                Assert.AreNotEqual(null, thisVal, dataMapping.DataProviderBrowsePath);

                // Assert.AreNotEqual(true, thisVal.ToString().IsEmpty(), dataMapping.ServerItemBrowsePath);
                if (thisVal.Value.IsNull())
                {
                    problem = problem.Add(dataMapping.ServerItemBrowsePath + ";" + thisVal.Value + ";" + thisVal.TimeStamp + ";" + dataMapping.DataProviderBrowsePath);
                }
                else
                {
                    fine = fine.Add(dataMapping.ServerItemBrowsePath + ";" + thisVal.Value + ";" + thisVal.TimeStamp);
                }
            }
            Console.WriteLine(fine);
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine(problem);
            if (!savePath.IsEmpty())
            {
                SavetoFile(savePath, problem.Add("", "", "", fine));
            }
        }

        /// <summary>
        /// The saveto file.
        /// </summary>
        /// <param name="path">
        /// The path.
        /// </param>
        /// <param name="contents">
        /// The contents.
        /// </param>
        private void SavetoFile(string path, string contents)
        {
            Assert.AreNotEqual(0, contents.Length);
            File.WriteAllText(path, contents, Encoding.UTF8);
            
        }

        /// <summary>
        /// The get top n health state group view properties test.
        /// </summary>
        [TestMethod]
        public void GetTopNHealthStateGroupViewPropertiesTest()
        {
            var helper = new StatusMappingHelper();
            var except =
                new[]
                    {
                        "Group", "RawData", "IsAvailable", "Server", "Description", "IsMaintenance", "isHidden", "Url", 
                        "AnalysisValue", "Rulename", "ServiceName", "HealthState", "Host", "Location", "Owner", 
                        "SourceConnector"
                    }.JoinFormat(",", string.Empty);
            var prop = helper.GetTopNHealthStateGroupViewProperties(5, 2, except);
            Console.WriteLine(prop.ToJson(JsonFormatting.Indented));
        }

        /// <summary>
        /// The dashboard repo.
        /// </summary>
        private FsDashboardRepository dashboardRepo = new FsDashboardRepository(GetConfiguration);

        /// <summary>
        /// Gets the get configuration.
        /// </summary>
        public static DashboardConfiguration GetConfiguration
        {
            get
            {
                var config = new DashboardConfiguration();

                config.FsNagiosConfiguration = new FsNagiosConfiguration("localhost", 3306, "nagios", "nagios", "nagios");
                return config;
            }
        }
    }
}