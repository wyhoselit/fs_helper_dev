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
    public class WebAppHelperTests
    {
        private WebAppHelper _webHelper;

        [TestInitialize]
        public void TestInit()
        {
            _webHelper = new WebAppHelper("http://localhost:55555");
            _webHelper.CacheTime = TimeSpan.FromMinutes(1);

        }
        [TestMethod()]
        public async Task WebAppHelperConnectionTest()
        {
            Assert.AreEqual(true, _webHelper.CanConnect, _webHelper.BaseUrl + "Cannot connect");
        }

        [TestMethod]
        public async Task GetTopNstateAnalysisViewTest()
        {
            var healthStateview = "/sdata/healthstate/topNstateAnalysisView/healthStateView_2.displayName";
            //healthStateview +=
            //    "?title=eStore 週邊介接系統&servicename=check url&group=estore&HostAlias=e_&replace=estore_(.*)=e_$1|.*URL Status=U|check.*=P";

            var opStaus = _webHelper.GetData(healthStateview);
            Assert.AreEqual(true, opStaus.Status);
            Console.WriteLine(opStaus.Data.ToJson());
            var dataitem = opStaus.Data.ToString().FromJson<StatusDataItem>();

            Console.WriteLine(dataitem.DisplayName);
            Console.WriteLine(dataitem.Value);
            Console.WriteLine(dataitem.TimeStamp);

        }
        [TestMethod]
        public async Task GetTopNPerfAnalysisViewTest()
        {
            var perfAnalysisView = "/sdata/performance/topNPerfAnalysisView/PerformanceView_0.DisplayName";
            //healthStateview +=
            //    "?title=eStore 週邊介接系統&servicename=check url&group=estore&HostAlias=e_&replace=estore_(.*)=e_$1|.*URL Status=U|check.*=P";
            perfAnalysisView += "?unit=%&page=2&pagesize=1";

            var opStaus = _webHelper.GetData(perfAnalysisView);
            Assert.AreEqual(true, opStaus.Status);
            Console.WriteLine(opStaus.Data.ToJson());
            var dataitem = opStaus.Data.ToString().FromJson<StatusDataItem>();

            Console.WriteLine(dataitem.DisplayName);
            Console.WriteLine(dataitem.Value);
            Console.WriteLine(dataitem.TimeStamp);

        }

        [TestMethod]
        public async Task GetTopNPerfAnalysisViewSingleSummaryTest()
        {
            var perfValueAvg = "/sdata/performance/topNPerfAnalysisView/analysisValue.avg";
                //healthStateview +=
                //    "?title=eStore ?梢?隞蝟餌絞&servicename=check url&group=estore&HostAlias=e_&replace=estore_(.*)=e_$1|.*URL Status=U|check.*=P";

                var opStaus = _webHelper.GetData(perfValueAvg);
                Assert.AreEqual(true, opStaus.Status);
                Console.WriteLine(opStaus.Data.ToJson());
                var dataitem = opStaus.Data.ToString().FromJson<StatusDataItem>();

                Console.WriteLine(dataitem.DisplayName);
                Console.WriteLine(dataitem.Value);
                Console.WriteLine(dataitem.TimeStamp);

         }

        [TestMethod()]
        public void GetTopNPerfAnalysisViewGetDataTest()
        {
            var perfAnalysisView = "/sdata/performance/topNPerfAnalysisView";
            //healthStateview +=
            //    "?title=eStore 週邊介接系統&servicename=check url&group=estore&HostAlias=e_&replace=estore_(.*)=e_$1|.*URL Status=U|check.*=P";
            perfAnalysisView += "?unit=%&page=1&pagesize=1@@TopNArray_0.DisplayName";

            var opStaus = _webHelper.GetData(perfAnalysisView);
            Assert.AreEqual(true, opStaus.Status);
            Console.WriteLine(opStaus.Data.ToJson());
            var dataitem = opStaus.Data.ToString().FromJson<StatusDataItem>();

            Console.WriteLine(dataitem.DisplayName);
            Console.WriteLine(dataitem.Value);
            Console.WriteLine(dataitem.TimeStamp);
        }

        [TestMethod()]
        public void GetTopNPerfAnalysisViewGetDataEmptyTest()
        {
            var perfAnalysisView = "/sdata/performance/topNPerfAnalysisView";
            //healthStateview +=
            //    "?title=eStore 週邊介接系統&servicename=check url&group=estore&HostAlias=e_&replace=estore_(.*)=e_$1|.*URL Status=U|check.*=P";
            perfAnalysisView += "?servicename=empty&page=1&pagesize=1@@analysisValue.sampleCount";

            var opStaus = _webHelper.GetData(perfAnalysisView);
            Assert.AreEqual(true, opStaus.Status, opStaus.ToJson());
            Console.WriteLine(opStaus.Data.ToJson());
            var dataitem = opStaus.Data.ToString().FromJson<StatusDataItem>();

            Console.WriteLine(dataitem.DisplayName);
            Console.WriteLine(dataitem.Value);
            Console.WriteLine(dataitem.TimeStamp);
        }

        [TestMethod()]
        public void GetTopNPerfAnalysisViewTopNArrayGetDataTest()
        {
            var perfAnalysisView = "/sdata/performance/topNPerfAnalysisView";
            //healthStateview +=
            //    "?title=eStore 週邊介接系統&servicename=check url&group=estore&HostAlias=e_&replace=estore_(.*)=e_$1|.*URL Status=U|check.*=P";
            perfAnalysisView += "?unit=%&page=2&pagesize=10@@TopNArray";

            var opStaus = _webHelper.GetData(perfAnalysisView);
            Assert.AreEqual(true, opStaus.Status);


            var dataitem = opStaus.Data as StatusDataItem;

            var jsonObject = (object[,])dataitem.Value;


            foreach (var obj in jsonObject)
            {
                Console.WriteLine(obj.ToJson());
            }

        }
        [TestMethod()]
        public void GetTopNPerfAnalysisViewTopNArrayGetFieldsDataTest()
        {
            var perfAnalysisView = "/sdata/performance/topNPerfAnalysisView";
            //healthStateview +=
            //    "?title=eStore 週邊介接系統&servicename=check url&group=estore&HostAlias=e_&replace=estore_(.*)=e_$1|.*URL Status=U|check.*=P";
            perfAnalysisView += "?unit=%&page=2&pagesize=10&fields=hostAlias,modificationTime,modificationTimeDisplay,objectName@@TopNArray";

            var opStaus = _webHelper.GetData(perfAnalysisView);
            Assert.AreEqual(true, opStaus.Status);


            var dataitem = opStaus.Data as StatusDataItem;

            var jsonObject = (object[,])dataitem.Value;


            foreach (var obj in jsonObject)
            {
                Console.WriteLine(obj.ToJson());
            }

        }

        [TestMethod()]
        public void GetTopNPerfAnalysisViewTopNArrayOneDiemnsionGetFieldsDataTest()
        {
            var perfAnalysisView = "/sdata/performance/topNPerfAnalysisView";
            //healthStateview +=
            //    "?title=eStore 週邊介接系統&servicename=check url&group=estore&HostAlias=e_&replace=estore_(.*)=e_$1|.*URL Status=U|check.*=P";
            perfAnalysisView += "?unit=%&page=2&pagesize=10&fields=hostAlias,modificationTime,modificationTimeDisplay,objectName@@TopNArray_0";

            var opStaus = _webHelper.GetData(perfAnalysisView);
            Assert.AreEqual(true, opStaus.Status);


            var dataitem = opStaus.Data as StatusDataItem;

            var jsonObject = (object[])dataitem.Value;


            foreach (var obj in jsonObject)
            {
                Console.WriteLine(obj.ToJson());
            }

            Console.WriteLine(jsonObject[0]);
            Console.WriteLine(jsonObject[1]);
        }

        [TestMethod()]
        public void GetTopNPerfAnalysisViewFormulaGetDataTest()
        {
            var perfAnalysisView = "/sdata/performance/topNPerfAnalysisView";
            //healthStateview +=
            //    "?title=eStore 週邊介接系統&servicename=check url&group=estore&HostAlias=e_&replace=estore_(.*)=e_$1|.*URL Status=U|check.*=P";
            //perfAnalysisView += @"?title=Freespace To Usage&objectName=""Free+Space+\(%\)""&formula=100-v&replace=.*\|(.*)||$1&replace=(.*?)\..*||$1";

            var opStaus = _webHelper.GetData(perfAnalysisView);
            Assert.AreEqual(true, opStaus.Status);
            Console.WriteLine(opStaus.Data.ToJson());
            var dataitem = opStaus.Data.ToString().FromJson<StatusDataItem>();

            Console.WriteLine(dataitem.DisplayName);
            Console.WriteLine(dataitem.Value);
            Console.WriteLine(dataitem.TimeStamp);
        }

        [TestMethod()]
        public void GetTopNPerfViewFormatTest()
        {
            var perfAnalysisView = "/sdata/performance/topNPerfView";
            //healthStateview +=
            //    "?title=eStore 週邊介接系統&servicename=check url&group=estore&HostAlias=e_&replace=estore_(.*)=e_$1|.*URL Status=U|check.*=P";
            //perfAnalysisView += @"?title=Freespace To Usage&objectName=""Free+Space+\(%\)""&formula=100-v&replace=.*\|(.*)||$1&replace=(.*?)\..*||$1";

            var opStaus = _webHelper.GetData(perfAnalysisView);
            Assert.AreEqual(true, opStaus.Status);
            Console.WriteLine(opStaus.Data.ToJson());
            var dataitem = opStaus.Data.ToString().FromJson<StatusDataItem>();

            Console.WriteLine(dataitem.DisplayName);
            Console.WriteLine(dataitem.Value);
            Console.WriteLine(dataitem.TimeStamp);
        }
    }
}