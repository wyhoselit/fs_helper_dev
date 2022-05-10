using Microsoft.VisualStudio.TestTools.UnitTesting;
using FSPSNetHelper.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FSPSNetHelper.Helper.Tests
{
    [TestClass()]
    public class ExcelExtensionsTests
    {
        [TestMethod()]
        public void ConvertXLS_XLSXTest()
        {
            var test = "Samples/拓樸鏈結光功率#1(2020-07-01 15-51-26).xls";
            var result = test.ConvertXLS_XLSX();
            Console.WriteLine($"{test} convert to {result}");
            Assert.AreNotEqual(result, null);

        }
    }
}