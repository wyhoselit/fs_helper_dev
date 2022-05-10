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
        public void GetMetricAlertTest()
        {
            //20 10 04
            var setting = new
            {
                Type = "VMWDatastore",
                metric = "spaceUsed",
                host = "virtualCenter",
                formula = "Val/1024",
                Alert = new
                {
                    Critical = "val > 95",
                    Warning = "val > 90"
                    //Information = "default"
                }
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
        public void GetMetricFormulaTest()
        {
            //20 10 04
            var setting = new
            {
                Type = "VMWDatastore",
                metric = "spaceUsed",
                host = "virtualCenter",
                formula = "Val/1024"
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
    }
}