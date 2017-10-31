using Microsoft.VisualStudio.TestTools.UnitTesting;
using FsWeb.Status.Engine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Foreshow.Helper;
using FsDashboard.Model.ViewModel;
using Newtonsoft.Json.Linq;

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
        public void WebAppHelperConnectionTest()
        {
            Assert.AreEqual(true, _webHelper.CanConnect, _webHelper.BaseUrl + "Cannot connect");
        }

        [TestMethod]
        public void GetTopNstateAnalysisViewTest()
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
        public void GetTopNPerfAnalysisViewTest()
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
        public void GetTopNPerfAnalysisViewSingleSummaryTest()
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
        public void GetTopNPerfAnalysisViewTopNArrayOverGetDataTest()
        {
            var perfAnalysisView = "/sdata/healthstate/topNAnalysisView";
            //healthStateview +=
            //    "?title=eStore 週邊介接系統&servicename=check url&group=estore&HostAlias=e_&replace=estore_(.*)=e_$1|.*URL Status=U|check.*=P";
            perfAnalysisView += "?group=xws&page=200&pagesize=1@@TopNArray";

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
            var perfAnalysisView = "/sdata/performance/topNAnalysisView";
            //healthStateview +=
            //    "?title=eStore 週邊介接系統&servicename=check url&group=estore&HostAlias=e_&replace=estore_(.*)=e_$1|.*URL Status=U|check.*=P";
            perfAnalysisView += "?fields=hostAlias,modificationTime,modificationTimeDisplay,objectName@@TopNArray";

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
        public void GetHealthStateSummaryGetFieldsDataByCacheTest()
        {
            var getvalue = @"/sdata/healthstate/topNAnalysisView.json?group=fsdb_frontend_a_service&monitorname=Availability;Object&replace=.*\.(.*?):.*!!$1&fields=hostAlias,host,displayname,healthState,healthStateColor,isMonitored,isMonitoredOpacity,isAvailable,isAvailableColor,inMaintenance,inMaintenanceColor,modificationTime,modificationTimeDisplay,updateTime,updateTimeDisplay,url,fullname,sourceConnector&pagesize=50@@HealthStateSummary";
           
            _webHelper.CacheUrl(getvalue);
            _webHelper.IsUseCachedData = true;
            _webHelper.UpdateCache();

            var opStaus = _webHelper.GetData(getvalue);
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
        public void GetTopNPerfAnalysisViewTopNArrayOneDiemnsionGetFieldsDataTest()
        {
            var perfAnalysisView = "/sdata/performance/topNAnalysisView.json";
            //healthStateview +=
            //    "?title=eStore 週邊介接系統&servicename=check url&group=estore&HostAlias=e_&replace=estore_(.*)=e_$1|.*URL Status=U|check.*=P";
            perfAnalysisView += "?unit=%&pagesize=10&fields=hostAlias,modificationTime,modificationTimeDisplay,objectName@@TopNArray_0";
           _webHelper.CacheUrl(perfAnalysisView);
            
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

        [TestMethod]
        public void JsonToCsvHelperTest()
        {
            var perfAnalysisView = "/sdata/performance/topNPerfAnalysisView";
            perfAnalysisView = "/sdata/performance/topNPerfView";
            //healthStateview +=
            //    "?title=eStore 週邊介接系統&servicename=check url&group=estore&HostAlias=e_&replace=estore_(.*)=e_$1|.*URL Status=U|check.*=P";
            //perfAnalysisView += @"?title=Freespace To Usage&objectName=""Free+Space+\(%\)""&formula=100-v&replace=.*\|(.*)||$1&replace=(.*?)\..*||$1";

            var opStaus = _webHelper.GetData(perfAnalysisView);
            Assert.AreEqual(true, opStaus.Status);

            var dataitem = opStaus.Data.ToString().FromJson<StatusDataItem>();

            var token = JToken.Parse(dataitem.Value.ToJson());
            if (token is JArray)
            {
                Console.WriteLine("is Array.");

            }
            else
            {
                var obj = JObject.Parse(dataitem.Value.ToJson());
                // Collect column titles: all property names whose values are of type JValue, distinct, in order of encountering them.
                var values = obj.DescendantsAndSelf()
                    .OfType<JProperty>()
                    .Where(p => p.Value is JValue)
                    .GroupBy(p => p.Name)
                    .ToList();
                var columns = values.Select(g => g.Key).ToArray();
                // Filter JObjects that have child objects that have values.
                var parentsWithChildren =
                    values.SelectMany(g => g)
                        .SelectMany(v => v.AncestorsAndSelf().OfType<JObject>().Skip(1))
                        .ToHashSet();
                // Collect all data rows: for every object, go through the column titles and get the value of that property in the closest ancestor or self that has a value of that name.
                var rows = obj
                    .DescendantsAndSelf()
                    .OfType<JObject>()
                    .Where(o => o.PropertyValues().OfType<JValue>().Any())
                    .Where(o => o == obj || !parentsWithChildren.Contains(o))
                    // Show a row for the root object + objects that have no children.
                    .Select(o => columns.Select(c => o.AncestorsAndSelf()
                        .OfType<JObject>()
                        .Select(parent => parent[c])
                        .Where(v => v is JValue)
                        .Select(v => (string)v)
                        .FirstOrDefault())
                        .Reverse() // Trim trailing nulls
                        .SkipWhile(s => s == null)
                        .Reverse());
                // Convert to CSV
                var csvRows = new[] { columns }.Concat(rows).Select(r => string.Join(",", r));
                var csv = string.Join("\n", csvRows);

                Console.WriteLine(csv);
            }

        }

        [TestMethod()]
        public async Task GetDataAsyncTest()
        {
            var perfAnalysisView = "/fsconnector.json";
            //healthStateview +=
            //    "?title=eStore 週邊介接系統&servicename=check url&group=estore&HostAlias=e_&replace=estore_(.*)=e_$1|.*URL Status=U|check.*=P";
            //perfAnalysisView += @"?title=Freespace To Usage&objectName=""Free+Space+\(%\)""&formula=100-v&replace=.*\|(.*)||$1&replace=(.*?)\..*||$1";

            var opStaus = await _webHelper.GetDataAsync(perfAnalysisView, new CancellationToken());
            Assert.AreEqual(true, opStaus.Status);
            Console.WriteLine(opStaus.Data.ToJson());
            var dataitem = opStaus.Data.ToString().FromJson<StatusDataItem>();

            Console.WriteLine(dataitem.DisplayName);
            Console.WriteLine(dataitem.Value);
            Console.WriteLine(dataitem.TimeStamp);
        }
    }
}