// --------------------------------------------------------------------------------------------------------------------
// <copyright file="TrafficFilterTests.cs" company="">
//   
// </copyright>
// <summary>
//   The traffic filter tests.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.FET.Model.Tests
{
    #region

    using System.Linq;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    #endregion

    /// <summary>
    /// The traffic filter tests.
    /// </summary>
    [TestClass()]
    public class TrafficFilterTests
    {
        /// <summary>
        /// The get hash code test.
        /// </summary>
        [TestMethod()]
        public void GetHashCodeTest()
        {
            Assert.Fail();
        }

        /// <summary>
        /// The traffic equals test.
        /// </summary>
        [TestMethod()]
        public void TrafficEqualsTest()
        {
            var trafficFilter = new TrafficFilter();

            var otherFilter = new TrafficFilter();

            Assert.AreEqual(trafficFilter, otherFilter);

            otherFilter.GroupId = "Test";
            Assert.AreNotEqual(trafficFilter, otherFilter);
            trafficFilter.GroupId = "test";
            Assert.AreEqual(trafficFilter, otherFilter);
            trafficFilter.GroupIds = "Hello Hi".Split().ToList();
            otherFilter.GroupIds = "Hi hello".Split().ToList();

            Assert.AreEqual(trafficFilter, otherFilter);
        }
    }
}