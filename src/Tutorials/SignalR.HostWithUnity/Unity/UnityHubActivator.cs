using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNet.SignalR.Hubs;
using Unity;

namespace SignalR.HostWithUnity.Unity
{
//    Step 2:
//Create an UnityHubActivator class.
//This class implements the IHubActivator interface. The Unity container is used in the public IHub Create(HubDescriptor descriptor) method.
    public class UnityHubActivator : IHubActivator
    {
        private readonly IUnityContainer _container;

        public UnityHubActivator(IUnityContainer container)
        {
            _container = container;
        }
        public IHub Create(HubDescriptor descriptor)
        {
            if(descriptor == null)
            {
                throw new ArgumentException("descriptor");
            }
            if(descriptor.HubType == null)
            {
                return null;
            }
            var hub = _container.Resolve(descriptor.HubType) ?? Activator.CreateInstance(descriptor.HubType);
            return hub as IHub;
        }
    }
}
