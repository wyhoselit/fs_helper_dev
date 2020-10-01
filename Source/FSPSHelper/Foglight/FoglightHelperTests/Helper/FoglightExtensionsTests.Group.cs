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
            var response = _foglightHelper.GetHostGroup();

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