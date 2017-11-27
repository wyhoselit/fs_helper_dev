using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Owin;

namespace SignalR.StockTicker.SignalR.StockTicker
{
    public static class Startup
    {
        public static void ConfigureSignalR(IAppBuilder app)
        {
            app.MapSignalR();
        }
    }
}