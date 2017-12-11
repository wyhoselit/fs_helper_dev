using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNet.SignalR;
using Microsoft.AspNet.SignalR.Hubs;
using Moq;
using Microsoft.Owin;

namespace SignalR.ChatHub.Services
{
    public class TestableChatHub : ChatHub
    {
       // //http://3amcode.blogspot.tw/2012/07/unit-testing-signalr-hubs.html
       // public Mock<IChatRepository> MockChatRepository { get; private set; }

       // public TestableChatHub(Mock<IChatRepository> mockChatRepository)
       //: base(mockChatRepository.Object)
       // {
       //     const string connectionId = "1234";
       //     const string hubName = "Chat";
       //     var mockConnection = new Mock<IConnection>();
       //     var mockUser = new Mock<IPrincipal>();
       //     var mockCookies = new Mock<RequestCookieCollection>();

       //     var mockRequest = new Mock<IRequest>();
       //     mockRequest.Setup(r => r.User).Returns(mockUser.Object);
       //     mockRequest.Setup(r => r.Cookies).Returns(mockCookies.Object);

       //     Clients = new ClientAgent(mockConnection.Object, hubName);
       //     Context = new HubCallerContext(mockRequest.Object, connectionId);

       //     var trackingDictionary = new TrackingDictionary();
       //     Caller = new StatefulSignalAgent(mockConnection.Object, connectionId, hubName, trackingDictionary);
       // }
    }
}
