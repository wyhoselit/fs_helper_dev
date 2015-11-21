using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace Foreshow.Helper.Tests
{
    [TestClass()]
    public class IntExtensionsTests
    {
        [TestMethod()]
        public void PercentTest()
        {
            Console.WriteLine(20.Percent(100));
            Console.WriteLine(100.Percent(100));
            Console.WriteLine(200.Percent(100));

            Console.WriteLine(200.Percent(100,60));

        }
    }
}
