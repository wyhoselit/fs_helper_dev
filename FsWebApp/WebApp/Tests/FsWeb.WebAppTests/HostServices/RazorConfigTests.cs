using fsWeb.WebApp.Core;

namespace FsWeb.WebAppTests.HostServices
{
    using System;

    using Foreshow.Helper;
    using Foreshow.Helper.Model;

    using FsWeb.WebApp.HostServices;
    using FsWeb.WebApp.ViewModels;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass()]
    public class RazorConfigTests
    {
        [TestMethod()]
        public void GetAssemblyNamesTest()
        {
            
            Console.Write(new RazorConfig().GetAssemblyNames().ToJson());
        }

        [TestMethod()]
        public void TestConvertToJson()
        {
            Console.WriteLine(new OperationStatus().ToJson());
            var configViewModel = new WebAppConnectorViewConfigViewModel();
            Console.WriteLine(new WebAppConnectorViewConfigViewModel().ToJson());
        }
    }
}
