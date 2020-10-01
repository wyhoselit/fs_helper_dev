using System;
using System.Collections.Generic;
using System.Linq;
using FoglightHelper;
using FoglightHelper.Model;
using FSPSHelper.Helper;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FoglightHelperTests
{
    public partial class FoglightExtensionsTests
    {
        [TestMethod]
        public void GetCurrentAlarmsDataTest()
        {
            //20 09 28
            var response = _foglightHelper.GetCurrentAlarmsData();
            Console.WriteLine(response.TraceLog);
            Assert.AreEqual(true, response.Status);

            var data = response.Data as List<FoglightAlarmData>;

            foreach (var foglightAlarmData in data.Take(10))
            {
                Console.WriteLine(foglightAlarmData.ToJson());
            }
        }
    }
}