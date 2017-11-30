using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Owin.Hosting;

namespace SignalR.ConsoleHost
{
    class Program
    {
        static void Main(string[] args)
        {
            //https://docs.microsoft.com/en-us/aspnet/signalr/overview/deployment/tutorial-signalr-self-host
            using (WebApp.Start<Startup>("http://localhost:6789"))
            {
                Console.WriteLine("Hubs Running @ http://localhost:6789");
                Console.ReadLine();
            }
                
            
        }
    }
}
