using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FsHelper.Repository.WebApp.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace FsHelper.Repository.WebApp.Models.Tests
{
    using Foreshow.Helper;
    using Foreshow.Helper.Model;

    using FsHelper.Repository.WebApp.ViewModels;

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
