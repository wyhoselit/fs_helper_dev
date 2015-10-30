// --------------------------------------------------------------------------------------------------------------------
// <copyright file="StringExtensionsTests.cs" company="">
//   
// </copyright>
// <summary>
//   The string extensions tests.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.Tests
{
    #region

    using System;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    #endregion

    /// <summary>
    /// The string extensions tests.
    /// </summary>
    [TestClass()]
    public class StringExtensionsTests
    {
        /// <summary>
        /// The join format test.
        /// </summary>
        [TestMethod()]
        public void JoinFormatTest()
        {
            var test = "Test1;Test2;Test3;Test4;".Split(';');

            Console.WriteLine(test.JoinFormat(",", "'{0}'"));
        }
    }
}