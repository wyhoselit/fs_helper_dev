using System;
using System.Threading.Tasks;
using Microsoft.AspNet.SignalR;
using Microsoft.AspNet.SignalR.Hubs;

namespace SignalR.ChatHub.Services
{
    //Add a using statement to reference the Microsoft.AspNet.SignalR.Hubs namespace.Then add the HubName attribute to the ChatHub class, for example[HubName("ChatHub")]. Finally, update your jQuery reference to the ChatHub class.
    [HubName("chat")]
    //ChatHub class derives from the Microsoft.AspNet.SignalR.Hub class. 
    public class ChatHub : Hub
    {
        //You can create public methods on your hub class and then access those methods by calling them from scripts in a web page.
        public void Send(string name, string message)
        {
            try
            {
                Clients.Caller.addNewMessage(name, message);
                ////same as above
                //Clients.Client(Context.ConnectionId).addNewMessage(name, message);

                ////except caller.
                //Clients.AllExcept(Context.ConnectionId).addNewMessage(name, message);


                //The hub in turn sends the message to all clients by calling Clients.All.addNewMessageToPage.
                //Use the Microsoft.AspNet.SignalR.Hub.Clients property to access all clients connected to this hub.
                //Clients.All.addNewMessageToPage(name, message, Context.ConnectionId);
            }
            catch (Exception exp)
            {
                
                throw;
            }
            
        }

        public void JoinRoom(string room)
        {
            // NOTE: this is not presisted - 
            Groups.Add(Context.ConnectionId, room);
        }

        public void SendMessage(string name, string message)
        {
            var msg = $"{name}: {message}<{Context.ConnectionId}>";
            Clients.All.newMessage(msg);
        }

        public void SendMessageToRoom(string room, string name, string message)
        {
            var msg = $"({room}){name}: {message}<{Context.ConnectionId}>";
            Clients.Group(room).newMessage(msg);
        }

        public void SendData(SendData data)
        {
            Clients.All.addNewSendDataToPage(data);
        }

        //public Task<int> SendDataAsync()
        //{
        //    //async .. work

        //}
        public override Task OnConnected()
        {
            SendMonitoringData("Connected", Context.ConnectionId);
            return base.OnConnected();
        }

        private void SendMonitoringData(string eventType, string connectionId)
        {
            var context = GlobalHost.ConnectionManager.GetHubContext<MonitorHub>();
            context.Clients.All.newEvent(eventType, connectionId);
        }

        public override Task OnDisconnected(bool stopCalled)
        {
            SendMonitoringData("Disconnected", Context.ConnectionId);
            return base.OnDisconnected(stopCalled);
        }

        public override Task OnReconnected()
        {
            SendMonitoringData("Reconnected", Context.ConnectionId);
            return base.OnReconnected();
        }
    }

    public class SendData
    {
        public string Name { get; set; }
        public string Message { get; set; }
    }
}