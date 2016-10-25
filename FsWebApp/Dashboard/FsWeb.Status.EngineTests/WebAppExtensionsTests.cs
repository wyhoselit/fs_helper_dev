using Microsoft.VisualStudio.TestTools.UnitTesting;
using FsWeb.Status.Engine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper;
using FsDashboard.Model.ViewModel;

namespace FsWeb.Status.Engine.Tests
{
    [TestClass()]
    public class WebAppExtensionsTests
    {
        private void PrintStatusUrlFormat(string id)
        {
            var baseUrl = "http://localhost:55555";
            var urlFormat = new StatusUrlFormat(baseUrl, id);

            Console.WriteLine($"Id: {id}");
            Console.WriteLine($"Complete Url : {urlFormat.Url}" );

            Assert.AreEqual(true, urlFormat.IsComplete());

            Console.WriteLine($"Url:{urlFormat.GetUrl()}");
            Console.WriteLine($"Query:{urlFormat.GetQuery()}");
            Console.WriteLine($"Property:{urlFormat.GetProperty()}");
            Console.WriteLine($"RequestId:{urlFormat.GetRequestId()}");
            Console.WriteLine("-----------------");

        }
        [TestMethod()]
        public void StatusGetUrlFormatTest()
        {

            PrintStatusUrlFormat("");
            PrintStatusUrlFormat("/test");
            PrintStatusUrlFormat("/Test@@getvalue,getvalue2");
            PrintStatusUrlFormat("/test?test=1");
            PrintStatusUrlFormat("/Test?test=asdr@@getvalue,getvalue2");
            PrintStatusUrlFormat("/Test?test=asdr&teswt=34@@getvalue,getvalue2");
            PrintStatusUrlFormat("/Test?test=asdr&teswt=34@@getvalue_1.get,getvalue[2].tetg");

            PrintStatusUrlFormat("/Test?test=asdr&teswt=34&search=中文@@getvalue_1.get,getvalue[2].tetg");
            PrintStatusUrlFormat("/Test tt?test=asdr&teswt=34&search=中文@@getvalue_1.get,getvalue[2].tetg");

            PrintStatusUrlFormat("/Test tt/get[0].test?test=asdr&teswt=34&search=中文@@getvalue_1.get,getvalue[2].tetg");
            PrintStatusUrlFormat("/Test tt/get[0].test,?test=asdr&teswt=34&search=中文@@getvalue_1.get,getvalue[2].tetg");

            PrintStatusUrlFormat("/sdata/fsConnector.json@@AlertStateColor");

            PrintStatusUrlFormat(@"/sdata/performance/topNPerfAnalysisView?title=Freespace To Usage&objectName=""Free+Space+\(%\)""&formula=100-v&replace=.*\|(.*)||$1&replace=(.*?)\..*||$1@@PerformanceView_0.HostAlias,PerformanceView_0.Displayname");
            PrintStatusUrlFormat(@"http://remote:5555/sdata/performance/topNPerfAnalysisView?title=Freespace To Usage&objectName=""Free+Space+\(%\)""&formula=100-v&replace=.*\|(.*)||$1&replace=(.*?)\..*||$1@@PerformanceView_0.HostAlias,PerformanceView_0.Displayname");
            PrintStatusUrlFormat(@"/sdata/performance/topNPerfAnalysisView/PerformanceView_0.HostAlias,PerformanceView_0.Displayname?title=Freespace To Usage&objectName=""Free+Space+\(%\)""&formula=100-v&replace=.*\|(.*)||$1&replace=(.*?)\..*||$1");

            PrintStatusUrlFormat("/sdata/djk;wer?query=sdjker&jsdlwfe=fe");

        }
    }
}