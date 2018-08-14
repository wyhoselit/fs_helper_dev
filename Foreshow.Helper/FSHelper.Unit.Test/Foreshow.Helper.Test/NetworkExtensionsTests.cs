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
    public class NetworkExtensionsTests
    {
        [TestMethod()]
        public void PingReplyTest()
        {
            var test = "10.2.10.10".PingReply();
            Assert.AreEqual(true, test.Status, test.ToJson());
            test = "10.2.10.90".PingReply();
            Assert.AreEqual(true, test.Status, test.ToJson());
        }
    }
}