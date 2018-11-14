using Microsoft.VisualStudio.TestTools.UnitTesting;
using FsWeb.Repository.Connectors.Scom.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FsWeb.Repository.Connectors.Scom.Helpers;

namespace FsWeb.Repository.Connectors.Scom.Helpers.Tests
{
    [TestClass()]
    public class ScomHealthStateExtensionsTests
    {
        [TestMethod()]
        public void GetTopHostNameTest()
        {
            var testData = @"RD-SCVMM.FSRD.Foreshow, Microsoft.SystemCenter.VirtualMachineManager.ProDiagnostics.2012.Target:RD-SCVMM.FSRD.Foreshow, RD-SCVMM.FSRD.Foreshow
RD-SCOMMS.FSRD.Foreshow, Microsoft.SystemCenter.WebConsoleWatcher:RD-SCOMMS.FSRD.Foreshow, Web Console Watcher(RD-SCOMMS.FSRD.Foreshow)
Operations Manager APM Data Transfer Service, Microsoft.SystemCenter.Apm.DataTransferService, Operations Manager APM Data Transfer Service
FSHCVPN, Microsoft.SystemCenter.HealthService:FSHCVPN, FSHCVPN
RD-SQL01.FSRD.Foreshow, Microsoft.SystemCenter.HealthService:RD-SQL01.FSRD.Foreshow, RD-SQL01.FSRD.Foreshow
RD-ADEX01.FSRD.Foreshow, Microsoft.SystemCenter.HealthService:RD-ADEX01.FSRD.Foreshow, RD-ADEX01.FSRD.Foreshow
RD-HV01.FSRD.Foreshow, Microsoft.SystemCenter.HealthService:RD-HV01.FSRD.Foreshow, RD-HV01.FSRD.Foreshow
FSRD-SQL2016.FSRD.Foreshow, Microsoft.SystemCenter.HealthService:FSRD-SQL2016.FSRD.Foreshow, FSRD-SQL2016.FSRD.Foreshow
RD-SCVMM.FSRD.Foreshow, Microsoft.SystemCenter.HealthService:RD-SCVMM.FSRD.Foreshow, RD-SCVMM.FSRD.Foreshow
RD-SCOMMS.FSRD.Foreshow, Microsoft.SystemCenter.HealthService:RD-SCOMMS.FSRD.Foreshow, RD-SCOMMS.FSRD.Foreshow
";

            foreach (var t in testData.Split('\n'))
            {
                Console.WriteLine(t);
                var c = t.Split(',');
                var topHost = c[0].GetTopHostName(c[1], c[2]);
                Console.WriteLine($"topHost = {topHost}");

            }
            
        }


        
    }
}