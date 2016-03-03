namespace FsWeb.Repository.Status.Tests
{
    #region

    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using System;
    using System.Collections.Generic;
    using System.IO;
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

        private void CheckMappingData(List<StatusDataMappingFormat> mapping)
        {
            var baseUrl = "http://localhost:55555/";
            WebAppHelper helper = new WebAppHelper(baseUrl);
            
            foreach (var mappingFormat in mapping)
            {
                Console.WriteLine(baseUrl + mappingFormat.DataProviderBrowsePath);

                var opData = helper.GetData(mappingFormat.DataProviderBrowsePath);

                if (!opData.Status)
                {
                   Console.WriteLine("cannot get ".Add(opData.ToJsonNullIgnore()));
                }
                else
                {
                    var dataItem = opData.Data.ToString().FromJson<StatusDataItem>();
                    Console.WriteLine("{0}: {1}",dataItem.Value,dataItem.TimeStamp.ToRelativeShortString());
                }
                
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
        public void TopNPerformanceAnalysisViewMappingCsvTest()
        {
            

            var assetPath = "Objects/User View/Data";
            //var saveFolder = @"E:\Projects\FSDashboard\TStarTelDashboard\Mapping";
            var helper = new StatusMappingHelper();
            var mapping = helper.TopNPerformanceAnalysisViewMapping(
                assetPath + "/TopN/PerformanceSample/",
                dpPath: "/sdata/performance/topNPerfAnalysisView/",
                query: "?title=CPU Usage"
                            + "&serviceName=CpuLoaded"
                            + "&unit=%"
                            + "&replace=:PROCESSOR.*",
                top: 9);
            Assert.AreNotEqual(0, mapping.Count);

            //CheckMappingData(mapping);
            Console.WriteLine(mapping.ToCsvFormat());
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