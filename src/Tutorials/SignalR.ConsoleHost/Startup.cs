using System;
using System.Reflection;
using Microsoft.AspNet.SignalR;
using Microsoft.Owin.Cors;
using Owin;

namespace SignalR.ConsoleHost
{
    public class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            try
            {
                var a = Assembly.LoadFrom("SignalR.ChatHub.Services.dll");
            }
            catch (Exception exp)
            {
                Console.WriteLine("Error LoadFrom Dll Services");
                Console.WriteLine(exp.Message);
            }
            app.Map("/signalr", map =>
                {
                    // Setup the cors middleware to run before SignalR.
                    // By default this will allow all origins. You can 
                    // configure the set of origins and/or http verbs by
                    // providing a cors options with a different policy.
                    map.UseCors(CorsOptions.AllowAll);

                    var hubConfiguration = new HubConfiguration
                    {
                        // You can enable JSONP by uncommenting line below.
                        // JSONP requests are insecure but some older browsers (and some
                        // versions of IE) require JSONP to work cross domain
                        // EnableJSONP = true
                    };

                    // Run the SignalR pipeline. We're not using MapSignalR
                    // since this branch is already runs under the "/signalr"
                    // path.
                    map.RunSignalR(hubConfiguration);
                });
            
        }
    }
}