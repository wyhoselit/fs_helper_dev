using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using S22.Xmpp;
using S22.Xmpp.Client;
using S22.Xmpp.Im;

namespace Hangouts.S22.Xmpp.Test
{
    [TestClass]
    [Ignore]
    public class SendMessageTests
    {
        [TestMethod]
        public void SendMessageTest()
        {
            string hostname = "xmpp-server.l.google.com";
            string username = "foreshow.support@gmail.com";
            string password = "F9741S7849";

            using (var hangout = new XmppClient(
                hostname,username,password))
            {
                hangout.Connect();

                var rosters = hangout.GetRoster();
                foreach (var roster in rosters)
                {
                    Console.WriteLine("Name" + roster.Name);
                    Console.WriteLine("Jid Group{0} {1}" 
                            , roster.Jid.Domain
                            ,roster.Name);
                }
                Console.WriteLine("Connected as "+hangout.Jid + Environment.NewLine);
                Console.WriteLine("is connected: " +hangout.Connected);
                var recipient = new Jid("slowhand.fs@gmail.com");
                var message = "Send from S22.Xmpp @ " + DateTime.Now.ToString("M/d H:m:s");
                var msg = new Message(recipient, message);
                msg.Type = MessageType.Chat;
                hangout.SendMessage(msg);
                
            }
        }
    }
}
