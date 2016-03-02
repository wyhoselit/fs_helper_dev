namespace FsWeb.Repository.Status.Tests
{
    #region

    using System;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    #endregion

    [TestClass]
    public class StatusMappingHelperTests
    {
        [TestMethod]
        public void TopNPerformanceAnalysisViewMappingCsvTest()
        {
            var assetPath = "Objects/User View/Data";
            //var saveFolder = @"E:\Projects\FSDashboard\TStarTelDashboard\Mapping";
            var helper = new StatusMappingHelper();
            var mapping = helper.TopNPerformanceAnalysisViewMapping(
                assetPath + "/TopN/PerformanceSample/",
                query: "?title=XWS Service" + "&servicename=Url" + "&group=xws" + "&replace=VMC(.*)P=$1",
                top: 12);
            Assert.AreNotEqual(0, mapping.Count);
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
            Console.WriteLine(mapping.ToCsvFormat());
            //CheckMappingData(mapping, Path.Combine(saveFolder, "xwsMapping.sample.csv"));

            // Console.WriteLine(mapping);
            //SavetoFile(Path.Combine(saveFolder, "xwsMapping.csv"), mapping.ToCsvFormat());
        }
    }
}