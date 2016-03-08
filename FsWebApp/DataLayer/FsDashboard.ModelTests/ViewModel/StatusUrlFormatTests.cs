using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FsDashboard.Model.ViewModel;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace FsDashboard.Model.ViewModel.Tests
{
    using Foreshow.Helper;

    [TestClass()]
    public class StatusUrlFormatTests
    {

        public void CheckUrlAndPrint(StatusUrlFormat urlFormat)
        {
            Console.WriteLine(urlFormat.ToJson());
            Assert.AreEqual(true, urlFormat.isComplete());
        }
        [TestMethod()]
        public void StatusUrlFormatTest()
        {
            var sDefault = new StatusUrlFormat();
            Assert.AreEqual(false, sDefault.isComplete());
            var baseUrl = "http://localhost:5555/";
            CheckUrlAndPrint(new StatusUrlFormat(baseUrl,
                @"http://remote:5555/sdata/performance/topNPerfAnalysisView?title=Freespace To Usage&objectName=""Free+Space+\(%\)""&formula=100-v&replace=.*\|(.*)||$1&replace=(.*?)\..*||$1@@PerformanceView_0.HostAlias,PerformanceView_0.Displayname"));
            

            CheckUrlAndPrint(new StatusUrlFormat(baseUrl,
                @"/sdata/performance/topNPerfAnalysisView?title=Freespace To Usage&objectName=""Free+Space+\(%\)""&formula=100-v&replace=.*\|(.*)||$1&replace=(.*?)\..*||$1@@PerformanceView_0.HostAlias,PerformanceView_0.Displayname"));
            

            CheckUrlAndPrint(new StatusUrlFormat(baseUrl,
                @"/sdata/performance/topNPerfAnalysisView/PerformanceView_0.HostAlias,PerformanceView_0.Displayname?title=Freespace To Usage&objectName=""Free+Space+\(%\)""&formula=100-v&replace=.*\|(.*)||$1&replace=(.*?)\..*||$1"));
            CheckUrlAndPrint(new StatusUrlFormat(baseUrl, "/sdata/djk;wer?query=sdjker&jsdlwfe=fe","propertyvalu"));
            
            CheckUrlAndPrint(new StatusUrlFormat(baseUrl,"/sdata/djk;wer?query=sdjker&jsdlwfe=fe"));
            CheckUrlAndPrint(new StatusUrlFormat(baseUrl));

        }
    }
}
