using Microsoft.VisualStudio.TestTools.UnitTesting;
using FSWebMonitor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FSWebMonitor.Tests
{
    [TestClass()]
    public class FsWebHelperTests
    {
        [TestMethod()]
        public void GetNTARawTest()
        {
            var fsWepHelper = new FsWebHelper();

            var ntaRaw = fsWepHelper.GetNTARaw("www.google.com");

            Console.WriteLine(ntaRaw);

        }
    }
}