using Foreshow.Helper;
using Microsoft.VisualStudio.TestTools.UnitTesting;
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

    using Foreshow.Helper.Model;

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

        [TestMethod()]
        public void ReplaceDictionaryTest()
        {
            var replacement = "abc;add,efg;ccc,eee;fff,ggg";

            Console.WriteLine(replacement.ReplaceDictionary().ToJson(JsonFormatting.Indented));
        }

        [TestMethod()]
        public void MultipleReplaceTest()
        {
            var org = "POSW08P";
            var replacement = "posw";
            Console.WriteLine(org.MultipleReplace(replacement));

        }

        private Type ItemType
        {
            get
            {
                return typeof(Double);
            }
        }

        [TestMethod()]
        public void ParseOrDefaultTest()
        {
            //var v = "";
            Type t = ItemType;
            Console.WriteLine(Convert.ChangeType("", t));
            Console.WriteLine(Convert.ChangeType("1", t));

        }
    }
}