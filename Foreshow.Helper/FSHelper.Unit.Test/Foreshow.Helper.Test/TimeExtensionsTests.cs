using Microsoft.VisualStudio.TestTools.UnitTesting;
using Foreshow.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Foreshow.Helper.Tests
{
    [TestClass()]
    public class TimeExtensionsTests
    {
        [TestMethod()]
        public void ToRelativeShortStringTest()
        {
            var total = 30002;
            var dBy = 3;

            Console.WriteLine("{0}  {1}",
                total/dBy,
                total % dBy
                );
        }
    }
}