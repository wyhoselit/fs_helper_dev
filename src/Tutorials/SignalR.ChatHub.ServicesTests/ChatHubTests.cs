using System;
using System.Dynamic;
using System.Linq;
using Microsoft.AspNet.SignalR.Hubs;
using Moq;
using Xunit;

namespace SignalR.ChatHub.ServicesTests
{
    public class ChatHubTests
    {
        //http://3amcode.blogspot.tw/2012/07/unit-testing-signalr-hubs.html

        [Fact]
        public void HubsAreMockableViaDynamic()
        {
            //https://stackoverflow.com/questions/10797368/unittest-signalr-hubs
            //https://docs.microsoft.com/en-us/aspnet/signalr/overview/testing-and-debugging/unit-testing-signalr-applications#dynamic
            bool sendCalled = false;
            var hub = new Services.ChatHub();
            //a test client is created using the Mock object from the Moq library, of type IHubCallerConnectionContext(in SignalR 2.1, assign dynamic for the type parameter.)
                var mockClients = new Mock<IHubCallerConnectionContext<dynamic>>();
            hub.Clients = mockClients.Object;
            dynamic all = new ExpandoObject();
            //The send function is then defined for the mock client so that it can be called by the ChatHub class. 
            all.send = new Action<string, string>((name, message) => {
                sendCalled = true;
            });
            mockClients.Setup(m => m.All).Returns((ExpandoObject)all);
            hub.Send("TestUser", "TestMessage");
            Assert.True(sendCalled);
        }
    }
}
