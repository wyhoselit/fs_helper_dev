using System;
using System.Threading;
using agsXMPP;
using agsXMPP.protocol.client;
using agsXMPP.Util;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Hangouts.agsXMPP.Test
{
    [TestClass]
    public class SendMsgTests
    {
        static bool _bWait;
        private XmppClientConnection _hangoutsConnection = HangoutsConnection();
        private static XmppClientConnection HangoutsConnection()
        {
            XmppClientConnection xmppCon = new XmppClientConnection();
            var sendJid = new Jid("foreshow.support@gmail.com");
            xmppCon.Password = "F9741S7849";
            xmppCon.Username = sendJid.User;
            xmppCon.Server = sendJid.Server;
            xmppCon.AutoAgents = false;
            xmppCon.AutoPresence = true;
            xmppCon.AutoRoster = true;
            xmppCon.AutoResolveConnectServer = true;
            return xmppCon;
        }

        private void ConnectHangouts()
        {
            try
            {
                _hangoutsConnection.OnRosterEnd += new ObjectHandler(xmppCon_OnRosterEnd);
                
                _hangoutsConnection.Open();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            Wait("Login to server, please wait");
        }

        private static void Wait(string statusMessage)
        {
            Console.WriteLine(statusMessage);
            int i = 0;
            _bWait = true;
            Console.Write("Connecting ...");
            while (_bWait)
            {
                i++;
                if (i == 60)
                    _bWait = false;
                Console.Write(" ... ");
                Thread.Sleep(500);
            }
        }
        private void xmppCon_OnRosterEnd(object sender)
        {
            _bWait = false;
            Console.WriteLine("All Contacts received.");
        }
        [TestMethod]
        public void SendMsgTest()
        {
            ConnectHangouts();
            var message = new Message();
            message.To = new Jid("slowhand.fs@gmail.com");
            message.Type = MessageType.chat;
            message.Body = "Hello from SendMsgTest @ " + DateTime.Now.ToString("M/d H:m:s");

            _hangoutsConnection.Send(message);

            _hangoutsConnection.Close();
                        
        }
    }
}
