using System.Web.Routing;
using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(SignalR.StockTicker.Startup), "Configuration")]
namespace SignalR.StockTicker
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            //Register the SignalR route
            //The server needs to know which URL to intercept and direct to SignalR.To do that you'll add and OWIN startup class.
            SignalR.StockTicker.Startup.ConfigureSignalR(app);
         
        }
    }
}
