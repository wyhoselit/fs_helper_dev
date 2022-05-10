using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using FoglightHelper;
using FoglightHelper.Model;
using FSPSHelper.Helper;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace FoglightHelperTests
{
    public partial class FoglightExtensionsTests
    {
        [TestMethod]
        public void GetCurrentAlarmsDataOutdateTest()
        {
            var outdateTime = DateTime.Now.AddDays(-1).DateTimeToUnixTimeMilliseconds();

            //20 09 28
            var setting = new
            {
                //forceUpdate = true,
                topn = 100,
                maxid = 600,
                outdateTime = outdateTime,
                sourceName = "VMW"
            };
            var response = _foglightHelper.GetCurrentAlarmsData(setting);
            Console.WriteLine(response.TraceLog);
            Assert.AreEqual(true, response.Status);

            var data = response.Data as List<FoglightAlarmData>;

            foreach (var foglightAlarmData in data.Take(10))
            {
                Console.WriteLine(foglightAlarmData.ToJson());
            }
        }
        [TestMethod]
        public void GetCurrentAlarmsDataTest()
        {
            //20 09 28
            var setting = new
            {
                //forceUpdate = true,
                topn = 100,
                maxid = 600
                //sourceName = "VMW"
            };
            var response = _foglightHelper.GetCurrentAlarmsData(setting);
            Console.WriteLine(response.TraceLog);
            Assert.AreEqual(true, response.Status);

            var data = response.Data as List<FoglightAlarmData>;

            foreach (var foglightAlarmData in data.Take(10))
            {
                Console.WriteLine(foglightAlarmData.ToJson());
            }
        }

        [TestMethod]
        public void GetSelectTokenTest()
        {
            var checkId = "ea4f4b8b-c55e-4882-b874-5682f08fb080";
            //checkId = "83696073-0154-413b-81c3-f1a33b9b6e14";
            //checkId = "bb94bb7b-0246-4f51-bc20-74fd3c62824c";
            var sampleJson = LoadJson("AlarmSample.json");

            //var allId = sampleJson.SelectTokens("$..uniqueId");

            //Console.WriteLine(allId.Count());

            //var thisId = allId.Where(w => w.ToString() == checkId);

            //Console.WriteLine(thisId.ToJson());

            var query = $"$..[?(@.uniqueId == '{checkId}')]";
            var test = sampleJson.SelectToken(query);


            Assert.AreNotEqual(null, test, query);

            Console.WriteLine(test);
        }

        public JObject LoadJson(string jsonFile)
        {
            using (var r = new StreamReader(jsonFile))
            {
                var json = r.ReadToEnd();
                return JsonConvert.DeserializeObject<JObject>(json);
            }
        }
    }
}