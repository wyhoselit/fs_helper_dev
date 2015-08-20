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
        private int port = 5222;
        private string password = "F9741S7849";
        private string username = "foreshow.support@gmail.com";

        [TestMethod]
        [Ignore]
        public void SendMessageSingleToTalkTest()
        {
            hostname = "talk.google.com";
            port = 5223;
            var xmp = new XmppAccesser(hostname,port, username, password);
            var message = "Send from XmppAccesser @ " + DateTime.Now.ToString("M/d H:m:s");
            var optStatus = xmp.SendMessage("slowhand.fs@gmail.com",
                message
                );
            Console.WriteLine(message);
            Console.WriteLine(optStatus.Message);
            Assert.AreEqual(true, optStatus.Status);
        }

        [TestMethod]
        public void SendMessageSingleTest()
        {
            var xmp = new XmppAccesser(hostname, username, password);
            var message = "Send from XmppAccesser @ " + DateTime.Now.ToString("M/d H:m:s");
            var optStatus = xmp.SendMessage("1ivgt4iywpg3415z2ng6ylvuc5@public.talk.google.com ",
                message
                );
            Console.WriteLine(message);
            Console.WriteLine(optStatus.Message);
            Assert.AreEqual(true, optStatus.Status);
        }
        [TestMethod]
        public void SendMessageMultiTest()
        {
            var xmp = new XmppAccesser(hostname, username, password);
            var message = "Send from XmppAccesser @ " + DateTime.Now.ToString("M/d H:m:s");
            var optStatus = xmp.SendMessage("slowhand.fs@gmail.com,foreshow.pub@gmail.com",
                message
                );
            Console.WriteLine(message);
            Console.WriteLine(optStatus.Message);
            Assert.AreEqual(true, optStatus.Status);
        }

                
        [TestMethod]
        public void RosterListTest()
        {
//            username = "foreshow.pub@gmail.com";
//            password = "97417849";
            var xmp = new XmppAccesser(hostname, username, password);
            var contacts = xmp.Contacts;

            Console.WriteLine(contacts.Count);

            foreach (var contact in contacts)
            {
                Console.WriteLine("Name: {0} id: {1} ", contact.Name,contact.Jid);
            }
        }

    }
}