using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNet.SignalR;
using Microsoft.AspNet.SignalR.Hubs;
using Microsoft.Owin.Hosting;
using SignalR.HostWithUnity.Model;
using SignalR.HostWithUnity.Unity;

namespace SignalR.HostWithUnity
{
    class Program
    {
//        Step 4:
//Register your UnityHubActivator class to the GlobalHost.DependencyResolver
        private static IHubContext _hubContext;
        static void Main(string[] args)
        {
            //https://www.codeproject.com/Articles/1218260/Creating-a-Real-time-Cryptocurrency-Websocket-API-Part-1-
            //https://damienbod.com/2013/11/05/using-signalr-with-unity/
            GlobalHost.DependencyResolver.Register(
                        typeof(IHubActivator),
                        () => new UnityHubActivator(UnityConfiguration.GetConfiguredContainer()));
            string url = "http://localhost:8888";
            using (WebApp.Start(url))
            {
                _hubContext = GlobalHost.ConnectionManager.GetHubContext<MyHub>();
                //The Hub class is now resolved using unity and standard constructor injection can be used.
                Console.WriteLine($"Server running on {url}");
                Console.WriteLine("Enter [w]/[e]/[r]/[c]");
                while (true)
                {
                    string key = Console.ReadLine();
                    if(key.ToUpper() == "W")
                    {
                        _hubContext.Clients.All.addMessage("server", "ServerMessage");
                        Console.WriteLine("Server Sending addMessage");
                    }
                    if (key.ToUpper() == "E")
                    {
                        _hubContext.Clients.All.heartbeat();
                        Console.WriteLine("Server Sending heartbeat\n");
                    }
                    if (key.ToUpper() == "R")
                    {
                        var helloModel = new HelloModel { Age = 37, Molly = "pushed direct from Server " };
                        _hubContext.Clients.All.sendHelloObject(helloModel);
                        Console.WriteLine("Server Sending sendHelloObject\n");
                    }
                    if (key.ToUpper() == "C")
                    {
                        break;
                    }
                }
                Console.WriteLine("Press Enter to Exit.");
                Console.ReadLine();
            }
        }
    }
}
