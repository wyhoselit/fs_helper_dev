// --------------------------------------------------------------------------------------------------------------------
// <copyright file="SendMessageTests.cs" company="">
//   
// </copyright>
// <summary>
//   The send message tests.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace xmpp.S22.Test
{
    #region

    using System;

    using global::S22.Xmpp;
    using global::S22.Xmpp.Client;
    using global::S22.Xmpp.Im;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    #endregion

    /// <summary>
    /// The send message tests.
    /// </summary>
    [TestClass]
    public class SendMessageTests
    {
        /// <summary>
        /// The send message test.
        /// </summary>
        [TestMethod]
        public void SendMessageTest()
        {
            var hostname = "google.com";
            var username = "foreshow.support@gmail.com";
            var password = "F9741S7849";

            using (var hangout = new XmppClient(hostname, username, password))
            {
                hangout.Connect();

                var rosters = hangout.GetRoster();
                foreach (var roster in rosters)
                {
                    Console.WriteLine("Name" + roster.Name);
                    Console.WriteLine("Jid Group{0} {1}", roster.Jid.Domain, roster.Name);
                }

                Console.WriteLine("Connected as " + hangout.Jid + Environment.NewLine);
                Console.WriteLine("is connected: " + hangout.Connected);
                var recipient = new Jid("slowhand.fs@gmail.com");
                var message = "Send from S22.Xmpp @ " + DateTime.Now.ToString("M/d H:m:s");
                var msg = new Message(recipient, message) { Type = MessageType.Chat };
                hangout.SendMessage(msg);
            }
        }
    }
}