using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNet.SignalR;
using Microsoft.AspNet.SignalR.Hubs;
using SignalR.HostWithUnity.DataAccess;

namespace SignalR.HostWithUnity
{
    [HubName("myhub")]
    public class MyHub : Hub
    {
        private readonly IRepositoryUnityTestClass _repositoryUnityTestClass;

        //Now the Hub class can use constructor injection.
        public MyHub(IRepositoryUnityTestClass repositoryUnityTestClass)
        {
            _repositoryUnityTestClass = repositoryUnityTestClass;    
        }
        public void AddMessage(string name, string message)
        {
            Console.WriteLine($"Hub Add Message: {name} => {_repositoryUnityTestClass.SayHello()}: {message}");
            Clients.All.addMessage(name, $"{_repositoryUnityTestClass.SayHello()}: {message}");
        }
    }
}
