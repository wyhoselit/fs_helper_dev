using Microsoft.VisualStudio.TestTools.UnitTesting;
using FsWeb.Status.Engine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper;
using FsDashboard.Model.ViewModel;

namespace FsWeb.Status.Engine.Tests
{
    [TestClass()]
    public class WebAppStatusHelperTests
    {
        [TestMethod()]
        public void TopNPerfAnalysisViewTest()
        {
            var topNPerfAnalysis = new TopNPerfAnalysisView();

            var prop = topNPerfAnalysis.ParseObjectProperties();

            foreach (var key in prop)
            {
                Console.WriteLine("key: {0}, value:{1}", key.Key, key.Value);
            }
        }
    }
}