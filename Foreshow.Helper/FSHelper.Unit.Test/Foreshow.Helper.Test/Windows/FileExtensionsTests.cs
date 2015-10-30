// --------------------------------------------------------------------------------------------------------------------
// <copyright file="FileExtensionsTests.cs" company="">
//   
// </copyright>
// <summary>
//   The file extensions tests.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.Windows.Tests
{
    #region

    using System;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    #endregion

    /// <summary>
    /// The file extensions tests.
    /// </summary>
    [TestClass]
    [Ignore]
    public class FileExtensionsTests
    {
        /// <summary>
        /// The get valid path test.
        /// </summary>
        [TestMethod]
        [TestCategory("Helper.Files")]
        public void GetValidPathTest()
        {
            var illegal = "\"M\"\\a/ry/ h**ad:>> a\\/:*?\"| li*tt|le|| la\"mb.?";

            Console.WriteLine(illegal.GetValidPath());
            Console.WriteLine(@"C:\Directory\Filename.ext\n".GetValidPath());

            // Assert.Fail();
        }
    }
}