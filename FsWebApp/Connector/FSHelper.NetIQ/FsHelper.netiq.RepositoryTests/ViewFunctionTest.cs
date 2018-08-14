using System;
using System.Text;
using System.Collections.Generic;
using FsHelper.Netiq.Repository.Helpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FsHelper.netiq.RepositoryTests
{
    /// <summary>
    /// Summary description for ViewFunctionTest
    /// </summary>
    [TestClass]
    public class ViewFunctionTest
    {
        [TestMethod]
        public void FnGetModKSNamesTest()
        {
            //RawKSName    ModKSName
            //2358:FS_PortHealth - UDP - 138  FS_PortHealth - UDP - 138
            //dbo.fnGetModKSNames(A.KPName) 
            var kpName = "2358:FS_PortHealth - UDP - 138";
            Console.WriteLine("KPName: " + kpName );
            Console.WriteLine("" + kpName.FnGetModKsNames());
            kpName = "FS_PortHealth - UDP - 138";
            Console.WriteLine("KPName: " + kpName);
            Console.WriteLine("" + kpName.FnGetModKsNames());
        }

        [TestMethod]
        public void FnGetRawLegendTest()
        {
            var legend = "Processing Time for URL www.google.com.tw^^sec";
            Console.WriteLine("Legend: " + legend);
            Console.WriteLine("rawLegend: " + legend.FnGetRawLegend());
            Console.WriteLine("Unit: " + legend.FnGetUnitsFromLegend());
            legend = "Processing Time for URL www.google.com.tw";
            Console.WriteLine("KPName: " + legend);
            Console.WriteLine("rawLegend: " + legend.FnGetRawLegend());
            Console.WriteLine("Unit: " + legend.FnGetUnitsFromLegend());

            legend = "Data (QDBIEC) space util^^% @VM89N010";
            Console.WriteLine("KPName: " + legend);
            Console.WriteLine("rawLegend: " + legend.FnGetRawLegend());
            Console.WriteLine("Unit: " + legend.FnGetUnitsFromLegend());

            legend = "Available data (QDBFSTest) space^^MB @VM89N010";
            Console.WriteLine("KPName: " + legend);
            Console.WriteLine("rawLegend: " + legend.FnGetRawLegend());
            Console.WriteLine("Unit: " + legend.FnGetUnitsFromLegend());


            legend = "urlcheck: http://www.yahoo.com.tw Status";
            Console.WriteLine("KPName: " + legend);
            Console.WriteLine("rawLegend: " + legend.FnGetRawLegend());
            Console.WriteLine("Unit: " + legend.FnGetUnitsFromLegend());
        }
    }
}
