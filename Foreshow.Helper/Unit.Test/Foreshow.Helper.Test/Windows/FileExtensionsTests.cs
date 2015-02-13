using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper.Windows;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace Foreshow.Helper.Windows.Tests
{
    [TestClass()]
    public class FileExtensionsTests
    {
        [TestMethod()]
        [TestCategory("Helper.Files")]
        public void GetValidPathTest()
        {

            string illegal = "\"M\"\\a/ry/ h**ad:>> a\\/:*?\"| li*tt|le|| la\"mb.?";
            
            Console.WriteLine(illegal.GetValidPath());
            Console.WriteLine(@"C:\Directory\Filename.ext\n".GetValidPath());
            //Assert.Fail();
        }
    }
}
