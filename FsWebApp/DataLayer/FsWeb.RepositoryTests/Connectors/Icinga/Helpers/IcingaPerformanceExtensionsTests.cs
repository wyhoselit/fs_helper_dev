using Microsoft.VisualStudio.TestTools.UnitTesting;
using FsWeb.Repository.Connectors.Icinga.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using CsQuery.ExtensionMethods;
using Foreshow.Helper;
using FsDashboard.Model;

namespace FsWeb.Repository.Connectors.Icinga.Helpers.Tests
{
    [TestClass()]
    public class IcingaPerformanceExtensionsTests
    {
        

        [TestMethod()]
        public void ToHealthStateTest()
        {
            var currentState = 0;
            
            if ("OK CPU Temperature now 40 w=70 c=75 no output".StringFilter(
                    "No output" +
                    "|Connection refused" +
                    "|timeout" +
                    "|timed out", "|") ||
                currentState == 3
                )
            {
                Console.WriteLine("Unknown");
            }
            else
            {
                Console.WriteLine($" {currentState}");
            }
        }
    }
}