using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SignalR.HostWithUnity.Client
{
    class Program
    {
        static void Main(string[] args)
        {
            var writer = Console.Out;
            var client = new CommonClient(writer);
            client.RunAsync("http://localhost:8888").Wait();
            Console.WriteLine("Press enter to exit.");
            Console.ReadLine();
        }
    }
}
