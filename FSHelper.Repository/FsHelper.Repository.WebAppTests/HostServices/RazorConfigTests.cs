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

    [TestClass()]
    public class RazorConfigTests
    {
        [TestMethod()]
        public void GetAssemblyNamesTest()
        {
            
            Console.Write(new RazorConfig().GetAssemblyNames().ToJson());
        }
    }
}
