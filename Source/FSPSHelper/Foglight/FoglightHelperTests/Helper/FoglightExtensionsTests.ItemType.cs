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
            var data = (List<FoglightItemHostGroup>) response.Data;

            Console.WriteLine($"Retrun {data.Count}");
            var allVirtual = data.Where(w => w.AllGroups.Contains("Virutal_"));
            var allDebug = data.Where(w => w.Host.Contains("sma"));

            var hostGroup = _foglightHelper.GetHostGroup().Data as Dictionary<string, FoglightItemHostGroup>;
            var hostGroupDebug = hostGroup.Keys.Where(w => w.Contains("21307594-162e-4153-a7ea-ef291e6ff4d7")).ToList();


            foreach (var item in data.Take(10))
            {
                Console.WriteLine(
                    $"{item.AllGroups}{item.Id}/{item.Type}: {item.Host}{item.HostType}{item.DetailType}/ {item.DetailName} ");
            }

            var idtoJsonArray = data.Select(s => s.Id).ToJson();

            Console.WriteLine(idtoJsonArray);
        }
    }
}