using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Reflection;
using Microsoft.AspNet.SignalR.Client;
using Microsoft.AspNet.SignalR.Hubs;
using Moq;
using Xunit;
using SignalR.ChatHub;
using SignalR.ChatHub.Services;

namespace SignalR.SimpleChat.Tests
{
    public class ChatHubTests
    {
        private IHubProxy chat;
        private List<string> messages = new List<string>();
        //https://xunit.github.io/docs/getting-started-desktop.html
        [Fact]
        public void HubsAreMockableViaDynamic()
        {
            var sendCalled = false;
            try
            {
                var a = Assembly.LoadFrom("SignalR.ChatHub.Services.dll");
            }
            catch (Exception exp)
            {
                Console.WriteLine("Error LoadFrom Dll Services");
                Console.WriteLine(exp.Message);
            }
            var hub = new ChatHub.Services.ChatHub();
            //a test client is created using the Mock object from the Moq library, of type IHubCallerConnectionContext(in SignalR 2.1, assign dynamic for the type parameter.)
            var mockClients = new Mock<IHubCallerConnectionContext<dynamic>>();
            // The IHubCallerConnectionContext interface is the proxy object with which you invoke methods on the client. 
            hub.Clients = mockClients.Object;
            dynamic all = new ExpandoObject();
            // The broadcastMessage function is then defined for the mock client so that it can be called by the ChatHub class. 
            all.broadcastMessage = new Action<string, string>((name, message) => { sendCalled = true; });
            mockClients.Setup(m => m.All).Returns((ExpandoObject) all);
            //The test engine then calls the Send method of the ChatHub class, which in turn calls the mocked broadcastMessage function.
            hub.Send("TestUser", "TestMessage");
            Assert.True(sendCalled);
        }

        public interface IClientContract
        {
            void broadcastMessage(string name, string message);
        }
    }
}