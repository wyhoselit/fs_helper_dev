using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper.FET.Model;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace Foreshow.Helper.FET.Model.Tests
{
    [TestClass()]
    public class TrafficFilterTests
    {
        [TestMethod()]
        public void GetHashCodeTest()
        {
            Assert.Fail();
        }

        [TestMethod()]
        public void TrafficEqualsTest()
        {
            var trafficFilter = new TrafficFilter();

            var otherFilter = new TrafficFilter();

            Assert.AreEqual(trafficFilter, otherFilter);

            otherFilter.GroupId = "Test";
            Assert.AreNotEqual(trafficFilter,otherFilter);
            trafficFilter.GroupId = "test";
            Assert.AreEqual(trafficFilter,otherFilter);
            trafficFilter.GroupIds = "Hello Hi".Split().ToList();
            otherFilter.GroupIds = "Hi hello".Split().ToList();

            Assert.AreEqual(trafficFilter, otherFilter);

        }
    }
}
