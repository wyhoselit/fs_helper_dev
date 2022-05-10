using Microsoft.VisualStudio.TestTools.UnitTesting;
using FSPSHelper.Helper;
using System;
using System.Collections.Generic;
using System.Text;

namespace FSPSHelper.Helper.Tests
{
    [TestClass()]
    public class StringExtensionsTests
    {
        [TestMethod()]
        public void FormulaTest()
        {
            var formula = "val > 95";

            Console.WriteLine(95.1.Formula(formula));
            Console.WriteLine(95.0.Formula(formula));

            Console.WriteLine(90.0.Formula(formula));
        }

        [TestMethod()]
        public void GetAlertTest()
        {
            var alert = new
            {
                Critical = "val > 95",
                Warning = "val > 90",
                //Information = "default"
            };

            Console.WriteLine(95.1.GetAlert(alert));

            Console.WriteLine(95.0.GetAlert(alert));
            Console.WriteLine(60.0.GetAlert(alert));

            
        }
        [TestMethod()]
        public void GetAlertJsonCodeTest()
        {
            var alert = new
            {
                Critical = "val \u003e 95",
                Warning = "val \u003e 90",
                //Information = "default"
            };

            Console.WriteLine(3.8.GetAlert(alert));

            Console.WriteLine(95.0.GetAlert(alert));
            Console.WriteLine(60.0.GetAlert(alert));

            
        }

    }
    
}