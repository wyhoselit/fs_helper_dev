// --------------------------------------------------------------------------------------------------------------------
// <copyright file="XmppAccesserTests.cs" company="">
//   
// </copyright>
// <summary>
//   The xmpp accesser tests.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.Communication.Xmpp.Tests
{
    #region

    using System;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    #endregion

    /// <summary>
    /// The xmpp accesser tests.
    /// </summary>
    [TestClass]
    public class XmppAccesserTests
    {
        /// <summary>
        /// The hostname.
        /// </summary>
        private string hostname = "xmpp.l.google.com";

        /// <summary>
        /// The password.
        /// </summary>
        private string password = "F9741S7849";

        /// <summary>
        /// The port.
        /// </summary>
        private int port = 5222;

        /// <summary>
        /// The username.
        /// </summary>
        private string username = "foreshow.support@gmail.com";

        /// <summary>
        /// The send message single to talk test.
        /// </summary>
        [TestMethod]
        [Ignore]
        public void SendMessageSingleToTalkTest()
        {
            hostname = "talk.google.com";
            port = 5223;
            var xmp = new XmppAccesser(hostname, port, username, password);
            var message = "Send from XmppAccesser @ " + DateTime.Now.ToString("M/d H:m:s");
            var optStatus = xmp.SendMessage("slowhand.fs@gmail.com", message);
            Console.WriteLine(message);
            Console.WriteLine(optStatus.Message);
            Assert.AreEqual(true, optStatus.Status);
        }

        /// <summary>
        /// The send message single test.
        /// </summary>
        [TestMethod]
        public void SendMessageSingleTest()
        {
            var xmp = new XmppAccesser(hostname, username, password);
            Console.WriteLine("Connected as " + xmp.Sender);

            foreach (var contact in xmp.Contacts)
            {
                Console.WriteLine(contact.Name);
            }

            var message = "Send from XmppAccesser @ " + DateTime.Now.ToString("M/d H:m:s");
            var mailTo = "slowhand.fs@gmail.com";
            var optStatus = xmp.SendMessage(mailTo, message);
            Console.WriteLine(message);
            Console.WriteLine(optStatus.Message);
            Assert.AreEqual(true, optStatus.Status);
        }

        /// <summary>
        /// The send message multi test.
        /// </summary>
        [TestMethod]
        public void SendMessageMultiTest()
        {
            var xmp = new XmppAccesser(hostname, username, password);
            var message = "Send from XmppAccesser @ " + DateTime.Now.ToString("M/d H:m:s");
            var optStatus = xmp.SendMessage("slowhand.fs@gmail.com,foreshow.pub@gmail.com", message);
            Console.WriteLine(message);
            Console.WriteLine(optStatus.Message);
            Assert.AreEqual(true, optStatus.Status);
        }

        /// <summary>
        /// The send message account fs jabber test.
        /// </summary>
        [TestMethod]
        public void SendMessageAccountFSJabberTest()
        {
            username = "fs.jabber@gmail.com";
            password = "F9741s7849";

            // hostname = "talk.google.com";
            // port = 5223;
            var xmp = new XmppAccesser(hostname, username, password);
            Console.WriteLine("Connected as " + xmp.Sender);

            foreach (var contact in xmp.Contacts)
            {
                Console.WriteLine("Name/Jid: {0}/{1}({2})", contact.Name, contact.Jid, contact.SubscriptionState);
            }

            // var xmp = new XmppAccesser(hostname, username, password);
            var message = "Test New line \n Send from XmppAccesser @ " + DateTime.Now.ToString("M/d H:m:s");
            var optStatus = xmp.SendMessage("slowhand.fs@gmail.com", message);
            Console.WriteLine(message);
            Console.WriteLine(optStatus.Message);
            Assert.AreEqual(true, optStatus.Status);
        }

        /// <summary>
        /// The account info ts start tel test.
        /// </summary>
        [TestMethod]
        public void AccountInfoTsStartTelTest()
        {
            username = "monitortstartel@gmail.com";
            password = "0973@star";

            // hostname = "talk.google.com";
            // port = 5223;
            var xmp = new XmppAccesser(hostname, username, password);
            Console.WriteLine("Connected as " + xmp.Sender);

            Console.WriteLine(xmp.Contacts.ToString("\n"));

            // foreach (var contact in xmp.Contacts)
            // {
            // Console.WriteLine("Name/Jid: {0}/{1}({2})",
            // contact.Name
            // , contact.Jid
            // , contact.SubscriptionState);
            // }
            // var message = "Send from XmppAccesser @ " + DateTime.Now.ToString("M/d H:m:s");
            // var sendTo = String.Empty;
            // sendTo = "34e2fr9s1lebr0vfy5fg9a6llm@public.talk.google.com";
            // sendTo = "Slowhand Huang";
            // sendTo = "1f6zuyo8zabqn2ttikwn30s7v0@public.talk.google.com";
            // var optStatus = xmp.SendMessage(sendTo,
            // message
            // );
            // Console.WriteLine(message);
            // Console.WriteLine(optStatus.Message);
            // Assert.AreEqual(true, optStatus.Status);
        }

        /// <summary>
        /// The send message account tstar tel test.
        /// </summary>
        [TestMethod]
        public void SendMessageAccountTstarTelTest()
        {
            username = "monitortstartel@gmail.com";
            password = "0973@star";

            // hostname = "talk.google.com";
            // port = 5223;
            var xmp = new XmppAccesser(hostname, username, password);
            Console.WriteLine("Connected as " + xmp.Sender);

            foreach (var contact in xmp.Contacts)
            {
                Console.WriteLine("Name/Jid: {0}/{1}({2})", contact.Name, contact.Jid, contact.SubscriptionState);
            }

            var message = "Send from XmppAccesser @ " + DateTime.Now.ToString("M/d H:m:s");
            var sendTo = string.Empty;

            sendTo = "weichichen0118@gmail.com,slowhand.fs@gmail.com,m751009@gmail.com";
            sendTo = "34e2fr9s1lebr0vfy5fg9a6llm@public.talk.google.com";

            var optStatus = xmp.SendMessage(sendTo, message);
            Console.WriteLine(message);
            Console.WriteLine(optStatus.Message);
            Assert.AreEqual(true, optStatus.Status);
        }

        /// <summary>
        /// The send message account error test.
        /// </summary>
        [TestMethod]
        public void SendMessageAccountErrorTest()
        {
            username = "error";
            var xmp = new XmppAccesser(hostname, username, password);
            var message = "Send from XmppAccesser @ " + DateTime.Now.ToString("M/d H:m:s");
            var optStatus = xmp.SendMessage("weichichen0118@gmail.com", message);
            Console.WriteLine(message);
            Console.WriteLine(optStatus.Message);
            Assert.AreEqual(false, optStatus.Status);
        }

        /// <summary>
        /// The send message server error test.
        /// </summary>
        [TestMethod]
        public void SendMessageServerErrorTest()
        {
            hostname = "xmpp.gmail.com";
            var xmp = new XmppAccesser(hostname, username, password);
            var message = "Send from XmppAccesser @ " + DateTime.Now.ToString("M/d H:m:s");
            var optStatus = xmp.SendMessage("slowhand.fs@gmail.com", message);
            Console.WriteLine(message);
            Console.WriteLine(optStatus.Message);
            Assert.AreEqual(false, optStatus.Status);
        }

        /// <summary>
        /// The roster list test.
        /// </summary>
        [TestMethod]
        public void RosterListTest()
        {
            username = "foreshow.pub@gmail.com";
            password = "97417849";
            var xmp = new XmppAccesser(hostname, username, password);
            var contacts = xmp.Contacts;

            Console.WriteLine(contacts.Count);

            foreach (var contact in contacts)
            {
                Console.WriteLine("Name: {0} id: {1} ", contact.Name, contact.Jid);
            }
        }
    }
}