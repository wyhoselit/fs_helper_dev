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
            foreach (var item in data.Take(10))
            {
                Console.WriteLine($"{item.Id}/{item.Type}: {item.Host}{item.HostType}/ {item.DetailName} ");
            }

            var idtoJsonArray = data.Select(s => s.Id).ToJson();

            Console.WriteLine(idtoJsonArray);
        }
    }
}