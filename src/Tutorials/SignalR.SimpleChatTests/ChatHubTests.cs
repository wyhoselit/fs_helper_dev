using Microsoft.VisualStudio.TestTools.UnitTesting;
using SignalR.SimpleChat;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNet.SignalR.Client;

namespace SignalR.SimpleChat.Tests
{
    
    [TestClass()]
    public class ChatHubTests
    {
        private IHubProxy chat;
        private List<string> messages = new List<string>();
            
        [TestMethod()]
        public void SendTest()
        {
            var hubConnection = new HubConnection("http://localhost:49859/Home/ChatRoom");
            chat = hubConnection.CreateHubProxy("chat");

            chat.On<string>("newMessage",
                msg => messages.Add(msg));
            hubConnection.Start().Wait();

            chat.Invoke<string>("sendMessage", "Hello from .net test");

            Assert.AreNotEqual(0, messages.Count);

        }
        [TestInitialize]
        private  void TestInit()
        {
        }
    }
}