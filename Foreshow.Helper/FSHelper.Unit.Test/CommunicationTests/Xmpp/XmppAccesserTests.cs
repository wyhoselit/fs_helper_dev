#region

using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

#endregion

namespace Foreshow.Helper.Communication.Xmpp.Tests
{
    [TestClass]
    public class XmppAccesserTests
    {
        private string hostname = "xmpp-server.l.google.com";
        private string password = "F9741S7849";
        private string username = "foreshow.support@gmail.com";

        [TestMethod]
        public void SendMessageSingleTest()
        {
            var xmp = new XmppAccesser(hostname, username, password);
            var message = "Send from XmppAccesser @ " + DateTime.Now.ToString("M/d H:m:s");
            var optStatus = xmp.SendMessage("slowhand.fs@gmail.com",
                message
                );
            Console.WriteLine(optStatus.Message);
            Assert.AreEqual(true, optStatus.Status);
        }
    }
}