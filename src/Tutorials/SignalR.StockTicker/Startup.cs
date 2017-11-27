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
            SignalR.StockTicker.Startup.ConfigureSignalR(app);
         
        }
    }
}
