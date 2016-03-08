namespace FsWeb.Repository.Status.Tests
{
    #region

    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    using Foreshow.Helper;
    using Foreshow.Helper.Model.SCOM;

    using FsDashboard.Model.ViewModel;
    using FsWeb.Status.Provider.Helpers;

    using Newtonsoft.Json.Linq;

    #endregion

    [TestClass]
    public class StatusMappingHelperTests
    {
        private List<string> browsePath;

        string baseUrl ;

        private WebAppHelper helper;

            [TestInitialize]
        public void TestInit()
        {
            var exportPath = @"E:\Projects\FSHelper.Dev\FsWebApp\WebApp\FsWeb.WebApp\App_Data\Types\TopView.xml";
            browsePath = exportPath.GetExportTypeFromFile().GetAllBrowserName();
            baseUrl = "http://localhost:55555/";
            helper = new WebAppHelper(baseUrl);

        }

        [TestMethod]
        public void TopNHealthStateAnalysisViewMappingTest()
        {
            var assetPath = "Objects/User View/NagiosData";
            var saveFolder = @"E:\Projects\FSDashboard\TStarTelDashboard\Mapping";
            var helper = new StatusMappingHelper();
            var mapping = helper.TopNHealthStateAnalysisViewMapping(
                assetPath + "/TopNAnalysis/XWSService/",
                query: "?title=XWS Service" + "&servicename=Url" + "&group=xws" + "&replace=VMC(.*)P=$1",
                top: 12);
            Assert.AreNotEqual(0, mapping.Count);
            CheckMappingData(mapping);


            //Console.WriteLine(mapping.ToCsvFormat());
            //, Path.Combine(saveFolder, "xwsMapping.sample.csv")
           

            // Console.WriteLine(mapping);
            //SavetoFile(Path.Combine(saveFolder, "xwsMapping.csv"), mapping.ToCsvFormat());
        }


        public void CreatePerfAnalysisViewMapping(string assetPath, string query, string savePath ="", int top = 20)
        {
            
            var helper = new StatusMappingHelper();
            var mapping = helper.TopNPerformanceAnalysisViewMapping(
                assetPath ,
                dpPath: "/sdata/performance/topNPerfAnalysisView",
                query: query,
                browseList: browsePath,
                top: top);
            Assert.AreNotEqual(0, mapping.Count);
            var checkfileName = (savePath.IsEmpty()) ? "" : 
                savePath.Replace(savePath.Extension(),"_check"+ savePath.Extension())
                ;
            CheckMappingData(mapping, checkfileName);
            if (checkfileName.IsEmpty())
            {
                Console.WriteLine(mapping
                .Where(w => !w.DataProviderBrowsePath.Match("url"))
                .ToList()
                .ToCsvFormat());
            }
            else
            {
                SavetoFile(savePath,
                    mapping
                .Where(w => !w.DataProviderBrowsePath.Match("url"))
                .ToList()
                .ToCsvFormat()
                    );
            }

        }


        [TestMethod]
        public void TopNPerformanceAnalysisViewMappingCsvTest()
        {

            var saveFolder = @"E:\WebApp\Mapping";

            var assetPath = "Objects/User View/Data";
            CreatePerfAnalysisViewMapping(
                assetPath + "/TopNAnalysisView/TopNPerfData/",
                "?title=CPU Usage"
                            + "&serviceName=Cpu"
                            + "&unit=%"
                            + "&replace=:PROCESSOR.*" 
                            + "&pagesize=17",
                            savePath: Path.Combine(saveFolder, "TopNPerfData.csv")
                            ,top: 17
                            
                );

            CreatePerfAnalysisViewMapping(
                assetPath + "/TopNAnalysisView/TopNTestData/",
                "?title=Freespace To Usage"
                    + "&objectName='Free Space .%'"
                           + "&formula=100-v"
                            + @"&replace=.*\|(.*)||$1"
                            + @"&replace=(.*?)\..*||$1"
                            + "&pagesize=20",
                            savePath: Path.Combine(saveFolder, "TopNTestDataDebug.csv"),
                            top: 20
                );


            CreatePerfAnalysisViewMapping(
                assetPath + "/TopNAnalysisView/TopNPercent/",
                "?title=Memory Usage"
                    + "&objectName=memory" 
                    + "&unit=%"
                    + @"&replace=:Mem(.*)Usage||($1)"
                     +"&pagesize=17",
                            savePath: Path.Combine(saveFolder, "TopNPercent.csv"),
                            top:17
                );
            
        }
        private void SavetoFile(string path, string contents)
        {
            Assert.AreNotEqual(0, contents.Length);
            File.WriteAllText(path, contents, Encoding.UTF8);

        }

        private void CheckMappingData(List<StatusDataMappingFormat> mapping, string savePath= "")
        {
            
            var successList = string.Empty;
            var failList = string.Empty;

            foreach (var mappingFormat in mapping)
            {
                //Console.WriteLine(baseUrl + mappingFormat.DataProviderBrowsePath);

                var opData = helper.GetData(mappingFormat.DataProviderBrowsePath);

                if (!opData.Status)
                {
                   failList =  failList.Add(
                        "{0},{1},{2}".FormatString(
                            baseUrl + mappingFormat.DataProviderBrowsePath,
                            opData.Message,
                            opData.Data.ToJsonNullIgnore()));

                }
                else
                {
                    var dataItem = opData.Data.ToString().FromJson<StatusDataItem>();
                    successList = successList.Add(
                        "{0},{1},{2}".FormatString(
                        baseUrl + mappingFormat.DataProviderBrowsePath,
                        dataItem.Value,dataItem.TimeStamp.ToRelativeShortString()
                        )
                        );
                }
                
            }
            if (savePath.IsEmpty())
            {

                Console.WriteLine(successList);
                Console.WriteLine(failList);
            }
            else
            {
                SavetoFile(savePath, successList.Add(failList));
            }

        }

        

        [TestMethod]
        public async Task TopNPerformanceProperty()
        {
            var perfAnalysis = new TopNPerfAnalysisView();
            perfAnalysis.HealthStateView.Add(new FsHealthStateView());
            perfAnalysis.PerformanceView.Add(new FsPerformanceView());
            var topNProp = perfAnalysis.ParseJsonProperties();

            foreach (var key in topNProp)
            {
                Console.WriteLine(key.Key);
            }
            //foreach (var propertyInfo in topN.GetAllPropertInfo())
            //{
            //    Console.WriteLine(propertyInfo.Name);
            //    foreach (var info in propertyInfo.PropertyType.GetAllPropertInfo())
            //    {

            //        Console.WriteLine("\t "+info.Name);
            //    }
            //}
        }

        [TestMethod]
        public async Task TopExportList()
        {
            var helper = new StatusMappingHelper();
            var replacePath = new Dictionary<string, string>();
            //replacePath.Add(@"\.value", "");
            //replacePath.Add("StateSummary", "Alert");
            replacePath.Add(@"\.", "_");
            replacePath.Add("performanceView_", "Top");

            var mapping = helper.GetTopNPerformanceViewProperties(10)
                .Select(s => s.MultipleReplace(replacePath))
                .OrderBy(o => o)
                ;
            var found = mapping.Where(w => browsePath.Any(f => w== f ));

            var notFound = mapping.Except(found);
            Console.WriteLine("Found");
            foreach (var item in found)
            {
                Console.WriteLine("\t" + item);
            }

            Console.WriteLine("Not Found");
            foreach (var item in notFound)
            {
                Console.WriteLine("\t" + item);
            }

            var dic = browsePath
                .OrderBy(o => o)
                .Where(w => found.Any(f => w == f))
                .Zip(found, (k, v) => new { k, v })
              .ToDictionary(x => x.k, x => x.v);

            foreach (var keyval in dic)
            {
                Console.WriteLine("{0},{1}", keyval.Key, keyval.Value);
            }
        }

       

        //    <ExportDataItem>
        //  <NodeId>F851B620EC73446681ABF628702C7978;3;s</NodeId>
        //  <BrowseName>Top[0]AlertState</BrowseName>
        //  <Description>Gray</Description>
        //  <DataType>12;0;i</DataType>
        //  <IsHistorizing>false</IsHistorizing>
        //  <IsVolatile>false</IsVolatile>
        //  <IsReadOnly>false</IsReadOnly>
        //  <IsOptionalModellingRule>false</IsOptionalModellingRule>
        //  <Value />
        //  <DataItemType>DataItem</DataItemType>
        //  <Low>0</Low>
        //  <High>0</High>
        //  <IsGuaranteedDelivery>false</IsGuaranteedDelivery>
        //  <Alarms />
        //  <Conditions />
        //  <ValueRank>-1</ValueRank>
        //</ExportDataItem>
    }
}