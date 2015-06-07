#region

using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

#endregion

namespace Foreshow.Helper.Windows.Tests
{
    [TestClass]
    [Ignore]
    public class FileExtensionsTests
    {
        [TestMethod]
        [TestCategory("Helper.Files")]
        public void GetValidPathTest()
        {
            var illegal = "\"M\"\\a/ry/ h**ad:>> a\\/:*?\"| li*tt|le|| la\"mb.?";

            Console.WriteLine(illegal.GetValidPath());
            Console.WriteLine(@"C:\Directory\Filename.ext\n".GetValidPath());
            //Assert.Fail();
        }
    }
}