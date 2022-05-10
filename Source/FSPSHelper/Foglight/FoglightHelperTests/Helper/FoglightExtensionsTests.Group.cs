using System;
using System.Collections.Generic;
using System.Linq;
using FoglightHelper;
using FoglightHelper.Model;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FoglightHelperTests
{
    public partial class FoglightExtensionsTests
    {
        [TestMethod]
        public void GetGroupDataTest()
        {
            var response = _foglightHelper.GetHostGroup(true);

            Console.WriteLine(response.Message);
            Console.WriteLine(response.TraceLog);

            Assert.AreEqual(true, response.Status);
            var groupList = response.Data as Dictionary<string, FoglightItemHostGroup>;

            foreach (var g in groupList.Keys.Take(5))
            {
                var thisGroup = groupList[g];

                Console.WriteLine(
                    $"{thisGroup.Host}({thisGroup.HostType}): [{thisGroup.AllGroups}] {thisGroup.AlarmAggregateFatalCount}/{thisGroup.AlarmAggregateCriticalCount}");
                //var data = test["data"];
            }

            foreach (var g in groupList.Keys.Where(w => w.Contains("c5c005b8-1dfc-4bb0-af71-a025cd39be1a")))
            {
                var thisGroup = groupList[g];

                Console.WriteLine(
                    $"{thisGroup.Host}({thisGroup.HostType}): [{thisGroup.AllGroups}] {thisGroup.AlarmAggregateFatalCount}/{thisGroup.AlarmAggregateCriticalCount}");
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