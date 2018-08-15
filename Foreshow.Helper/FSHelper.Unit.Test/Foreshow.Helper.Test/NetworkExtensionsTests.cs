using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Foreshow.Helper.Tests
{
    [TestClass]
    public class NetworkExtensionsTests
    {
        [TestMethod]
        public void PingReplyTest()
        {
            var test = "10.2.10.10".PingReply();
            Assert.AreEqual(true, test.Status, test.ToJson());
            test = "10.2.10.90".PingReply();
            Assert.AreEqual(true, test.Status, test.ToJson());
        }

        [TestMethod]
        public void CheckHostNameTest()
        {
            Assert.AreEqual(true, "10.2.10.10".CheckHostName(), "10.2.10.10");
            Assert.AreEqual(true, "10.2.10".CheckHostName(), "10.2.10");
            Assert.AreEqual(true, "localhost".CheckHostName(), "localhost");
            Assert.AreEqual(false, ".".CheckHostName(), ".");
            Assert.AreEqual(false, "(local)".CheckHostName(), "(local)");
            Assert.AreEqual(false, "server,104".CheckHostName(), "server,104");
        }
    }
}