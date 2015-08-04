using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper.FET.Helpers;
using Foreshow.Helper.FET.Model;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace Foreshow.Helper.FET.Helpers.Tests
{
    [TestClass()]
    public class LogStatusEngineTests
    {
        private static readonly LogFileConfiguration CONFIG = new LogFileConfiguration
        {
            LogFolder = @"SampleLog\LogStatus"
        };

        /// <summary>
        ///     The _traffic repo we call in this class.
        /// </summary>
        private readonly LogStatusEngine _engine = new LogStatusEngine(CONFIG);


        [TestMethod()]
        public void GetLogStatusNodesTest()
        {
            var nodes = _engine.GetLogStatusNodes();
            Assert.AreNotEqual(0, nodes.Count);

            Console.WriteLine("LogStatus Nodes Info: {0}",
                nodes.Information);
        }
    }
}
