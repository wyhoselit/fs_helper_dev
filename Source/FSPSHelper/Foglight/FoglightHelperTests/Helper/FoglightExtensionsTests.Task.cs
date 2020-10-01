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
        public void GetCurrentTaskTest()
        {
            var response = _foglightHelper.GetCurrentTask();
            Console.WriteLine(response.TraceLog);
            Assert.AreEqual(true , response.Status);
            var data = response.Data as List<FoglightTaskData>;
            foreach (var task in data.Take(10))
            {
                Console.WriteLine(task.ToJsonNullIgnore());
            }
            Console.WriteLine($"Total Task #{data.Count}");
        }

        [TestMethod]
        public void GetCurrentAllTaskTest()
        {
            var setting = new
            {
                timeRangeHour = 24 * 7,
                failedOnly = false
            };
            var response = _foglightHelper.GetCurrentTask(setting);
            Console.WriteLine(response.TraceLog);
            Assert.AreEqual(true, response.Status);
            var data = response.Data as List<FoglightTaskData>;

            foreach (var task in data.Take(10))
            {
                Console.WriteLine(task.ToJsonNullIgnore());
            }
            Console.WriteLine($"Total Task #{data.Count}");
        }

    }
}