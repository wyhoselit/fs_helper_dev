using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNet.SignalR.Hubs;
using SignalR.HostWithUnity.DataAccess;
using Unity;
using Unity.Lifetime;

namespace SignalR.HostWithUnity.Unity
{
//    Step 3:
//Create an UnityConfiguration class and register your Hub class. Important is the IHubActivator registry:
    public class UnityConfiguration
    {
        private static Lazy<IUnityContainer> container = new Lazy<IUnityContainer>(()=>
        {
            var container = new UnityContainer();
            RegistertTypes(container);
            return container;
        }
        );
        public static IUnityContainer GetConfiguredContainer()
        {
            return container.Value;
        }

        private static void RegistertTypes(IUnityContainer unityContainer)
        {
            unityContainer.RegisterType<MyHub, MyHub>(new ContainerControlledLifetimeManager());
            unityContainer.RegisterType<IHubActivator, UnityHubActivator>(new ContainerControlledLifetimeManager());
            unityContainer.RegisterType<IRepositoryUnityTestClass, RepositoryUnityTestClass>();
        }
    }
    
}
