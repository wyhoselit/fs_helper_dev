using System;
using Foreshow.Helper;
using FsDashboard.Model.ViewModel;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FsWeb.Status.Engine.Tests
{
    [TestClass]
    public class WebAppStatusHelperTests
    {
        [TestMethod]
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