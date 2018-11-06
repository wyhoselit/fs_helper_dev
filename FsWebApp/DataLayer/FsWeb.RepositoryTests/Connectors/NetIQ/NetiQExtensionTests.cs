using System;
using FsHelper.Netiq.Model;
using FsWeb.Repository.Connectors.Netiq.Helpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FsWeb.RepositoryTests.Connectors.NetIQ
{
    [TestClass]
    public class NetiQExtensionTests
    {
        [TestMethod]
        public void GetHostPingResponseTimeTest()
        {
            var view = new NetiqPerformanceDataView
            {
                MachineName = "WIN-6KNPEI7O8LG",
                ModLegend = "PingMachine Response Time: D02403-NDFT-DB4"
            };
            var machineName = view.MachineName.GetHost(view.ModLegend);

            Console.WriteLine($"{view.MachineName}, {view.ModLegend} = {machineName}");
        }
    }
}
