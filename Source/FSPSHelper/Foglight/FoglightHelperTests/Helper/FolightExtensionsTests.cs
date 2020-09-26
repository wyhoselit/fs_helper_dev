using Microsoft.VisualStudio.TestTools.UnitTesting;
using FoglightHelper.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FoglightHelper.Model;
using FSPSHelper.Helper;
using Newtonsoft.Json.Linq;

namespace FoglightHelper.Helper.Tests
{
    [TestClass()]
    public class FolightExtensionsTests
    {
        private FoglightHelper _foglightHelper;
        public FolightExtensionsTests()
        {
            var baseUrl = "https://localhost:8443/api/v1";
            var key = "00f66b8d698ae4:d8a97f4b28673712ed5b4449";

            _foglightHelper = new FoglightHelper(baseUrl, key);
            Console.WriteLine(_foglightHelper.OperationStatus.TraceLog);
            Assert.AreEqual(true, _foglightHelper.OperationStatus.Status);
            
        }
        [TestMethod]
        public void GetMultiMetricTest()
        {
            var setting = new
            {
                Type = "LogicalDisk",
                metric = "capacityUsed;spaceUsed;totalSpace"
            };
            var response = _foglightHelper.GetMetricData(setting);
            Console.WriteLine(response.Message);
            Console.WriteLine(response.TraceLog);
            Assert.AreEqual(true, response.Status);
            var data = response.Data as List<FoglightMetricData>;

            Console.WriteLine($"Number of data return {data.Count}");
            foreach (var foglightMetricData in data.Take(10))
            {
                Console.WriteLine(foglightMetricData.ToJsonNullIgnore());
            }
        }


        [TestMethod]
        public void GetMetricTest()
        {
            var setting = new
            {
                Type = "Memory",
                metric = "utilization"
            };
            var response = _foglightHelper.GetMetricData(setting);
            Console.WriteLine(response.Message);
            Console.WriteLine(response.TraceLog);
            Assert.AreEqual(true, response.Status);
            var data = response.Data as List<FoglightMetricData>;

            Console.WriteLine($"Number of data return {data.Count}");
            foreach (var foglightMetricData in data.Take(10))
            {
                Console.WriteLine(foglightMetricData.ToJsonNullIgnore());
            }
        }
        [TestMethod()]
        public void GetItemDataTest()
        {
            var setting = new
            {
                Type = "Memory"
            };
            var response = _foglightHelper.GetItemData(setting);
            
            Console.WriteLine(response.Message);
            Console.WriteLine(response.TraceLog);
            
            Assert.AreEqual(true, response.Status);
            var data = (List<FoglightItemHostGroup>)response.Data;

            Console.WriteLine($"Retrun {data.Count}");
            foreach (var item in data.Take(10))
            {
                Console.WriteLine($"{item.Id}/{item.Type}: {item.Host}{item.HostType}/ {item.DetailName} ");
            }

            var idtoJsonArray = data.Select(s => s.Id).ToJson();

            Console.WriteLine(idtoJsonArray);
        }
        [TestMethod()]
        public void GetGroupDataTest()
        {
           
            var response = _foglightHelper.GetHostGroup();

            Console.WriteLine(response.Message);
            Console.WriteLine(response.TraceLog);

            Assert.AreEqual(true, response.Status);
            var groupList = response.Data as Dictionary<string,FoglightItemHostGroup>;

            foreach (var g in groupList.Keys.Take(5))
            {
                var thisGroup = groupList[g];

                Console.WriteLine($"{thisGroup.Host}({thisGroup.HostType}): [{thisGroup.AllGroups}] {thisGroup.AlarmAggregateFatalCount}/{thisGroup.AlarmAggregateCriticalCount}");
                //var data = test["data"];
            }

            response = _foglightHelper.GetHostGroup();

            Console.WriteLine(response.TraceLog);
            Assert.AreEqual(true, response.Status);


            //https://www.newtonsoft.com/json/help/html/SelectToken.htm
            //var allGroup = test.SelectToken("$.*").Select(s => s).ToList();
            //foreach (var g in allGroup)
            //{
            //    Console.WriteLine($"{g["name"]}:{g["uniqueId"]}");
            //}
        }
    }
}