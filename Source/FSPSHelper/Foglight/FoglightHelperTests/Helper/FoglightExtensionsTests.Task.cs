using System;
using System.Linq;
using FoglightHelper;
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
            Assert.AreEqual(true, response.Status, response.Data.ToJson());

            //Console.WriteLine(response.Data.ToJson());
            var data = response.Data.ToJObject();

            var serverSummary = data.GetJToken("serverSummary");
            var failedTask = data.GetJToken("Failed");
            foreach (var task in failedTask.Take(10))
            {
                Console.WriteLine(task.ToJsonNullIgnore());
            }

            Console.WriteLine($"Failed Task #{failedTask.Count()}");


            foreach (var server in serverSummary.Take(10))
            {
                Console.WriteLine(server.ToJsonNullIgnore());
            }

            Console.WriteLine($"Server #{serverSummary.Count()}");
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

            Assert.AreEqual(true, response.Status, response.Data.ToJson());

            //Console.WriteLine(response.Data.ToJson());
            var data = response.Data.ToJObject();

            var serverSummary = data.GetJToken("serverSummary");
            var failedTask = data.GetJToken("Failed");
            var allTasks = data.GetJToken("AllTasks");
            foreach (var task in allTasks.Take(10))
            {
                Console.WriteLine(task.ToJsonNullIgnore());
            }

            Console.WriteLine($"Total Task #{allTasks.Count()}");

            foreach (var task in failedTask.Take(10))
            {
                Console.WriteLine(task.ToJsonNullIgnore());
            }

            Console.WriteLine($"Failed Task #{failedTask.Count()}");


            foreach (var server in serverSummary.Take(10))
            {
                Console.WriteLine(server.ToJsonNullIgnore());
            }

            Console.WriteLine($"Server #{serverSummary.Count()}");
        }
    }
}