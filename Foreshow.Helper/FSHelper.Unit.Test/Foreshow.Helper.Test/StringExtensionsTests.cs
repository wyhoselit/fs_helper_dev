using System.Text;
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
    using System.Linq;
    using System.Text.RegularExpressions;

    using Foreshow.Helper.Model;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    #endregion

    /// <summary>
    ///     The string extensions tests.
    /// </summary>
    [TestClass]
    public class StringExtensionsTests
    {

        [TestMethod]
        public void TestMatchTest()
        {
            var test = "abcdefgh";
            var m = "abc";
            Assert.AreEqual(true, test.Match(m), "not match " + m);
            m = "efg";
            Assert.AreEqual(true, test.Match(m), "not match " + m);
            m = "EFG";
            Assert.AreEqual(true, test.Match(m), "not match " + m);
            m = "^abc";
            Assert.AreEqual(true, test.Match(m), "not match " + m);
            m = "^efg";
            Assert.AreEqual(false, test.Match(m), "not match " + m);
            m = "^abcdefgh$";
            Assert.AreEqual(true, test.Match(m), "not match " + m);

            m = "^abcd$";
            Assert.AreEqual(false, test.Match(m), "not match " + m);

        }

        /// <summary>
        ///     The join format test.
        /// </summary>
        [TestMethod]
        public void JoinFormatTest()
        {
            var test = "Test1;Test2;Test3;Test4;".Split(';');

            Console.WriteLine(test.JoinFormat(",", "'{0}'"));
        }

        [TestMethod]
        public void ReplaceDictionaryTest()
        {
            var replacement = "abc;add,efg;ccc,eee;fff,ggg";

            Console.WriteLine(replacement.ReplaceDictionary().ToJson(JsonFormatting.Indented));
        }

        [TestMethod]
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

        [TestMethod]
        public void ParseOrDefaultTest()
        {
            //var v = "";
            Type t = ItemType;
            Console.WriteLine(Convert.ChangeType("", t));
            Console.WriteLine(Convert.ChangeType("1", t));
        }

        [TestMethod()]
        public void SplitQuoteTest()
        {
            Console.WriteLine("test dets cjkldw sdf".SplitQuote().ToJson());

            Console.WriteLine(@"test dets ""cjkldw sdf""".SplitQuote().ToJson());

        }

        [TestMethod()]
        public void SplitRegTest()
        {
            var str = @"test dets ""cjkldw sdf""";
            str = @"test dets 'cjkldw sdf'";
            var splitter = " ";
            var replace = new char[] { '"', '\'', '[', ']', '(', ')', '|', '#' };

            var rp = Regex.Split(str, "(?<=^[^\"]*(?:\"[^\"]*\"[^\"]*)*)" + splitter + "(?=(?:[^\"]*\"[^\"]*\")*[^\"]*$)");
            foreach (var s in rp)
            {
                Console.WriteLine(s + ":" + s.Trim(replace));
            }


            Console.WriteLine("test dets cjkldw sdf".SplitReg().ToJson());

            Console.WriteLine(@"test dets ""cjkldw sdf""".SplitReg().ToJson());
            Console.WriteLine(@"test dets (cjkldw sdf)".SplitReg().ToJson());

        }

        [TestMethod()]
        public void SplitSingleQuoteTest()
        {
            string input = "one 'two two' three \"four four\" five six";
            var replace = new char[] { '"', '\'' };
            var parts =
                Regex.Matches(input, @"[\""'].+?[\""']|[^ ]+")
                    .Cast<Match>()
                    .Select(m => m.Value.Trim(replace))
                    .ToList();
            Console.WriteLine(parts.ToJson());
        }

        [TestMethod()]
        public void ToDefaultToUtf8Test()
        {
            var test = "Status 中文問題 Json 跟目前用FsWebapp 問題看起來是同樣的問題";
            Console.WriteLine($"{test} :  {test.ToDefaultToUtf8()}: {test.ToUtf8()}");
            Console.WriteLine($"ANSI: {test.ToUtf8ToANSI()}");
            Console.WriteLine($"Default: {test.ToUtf8ToDefault()}: ASCII: {test.ToUTF8toASCII()}");

            Console.WriteLine("++++++++++++++");

            Console.WriteLine(Encoding.Default.GetString( Encoding.Default.GetBytes(test)
                        ));
            Console.WriteLine(Encoding.Default.GetString(
                Encoding.Convert(Encoding.Default, Encoding.UTF8, Encoding.Default.GetBytes(test))
                        ));

            Console.WriteLine(Encoding.Default.GetString(
                Encoding.Convert(Encoding.Default, Encoding.UTF8, Encoding.UTF8.GetBytes(test))
                        ));

            Console.WriteLine(Encoding.Default.GetString(
                Encoding.Convert(Encoding.UTF8, Encoding.Default, Encoding.UTF8.GetBytes(test))
                        ));
            Console.WriteLine("++++++++++++++");
            Console.WriteLine(Encoding.Default.GetString(Encoding.UTF8.GetBytes(test)
                        ));
            Console.WriteLine(Encoding.Default.GetString(
                Encoding.Convert(Encoding.UTF8, Encoding.Default, Encoding.UTF8.GetBytes(test))
                        ));

            Console.WriteLine("++++++++++++++");
            Console.WriteLine(Encoding.Default.GetString(
                         Encoding.Convert(Encoding.UTF8, Encoding.Default, Encoding.Default.GetBytes(test))
                        //Encoding.Default.GetBytes(str)
                        ));
            test = "AcciÃ³n";
            Console.WriteLine($"{test} :  {test.ToDefaultToUtf8()}: {test.ToUtf8()}");
            Console.WriteLine($"Default: {test.ToUtf8ToDefault()}");

            test = "dayâ€™s";
            Console.WriteLine($"{test} :  {test.ToDefaultToUtf8()}: {test.ToUtf8()}");
            Console.WriteLine($"Default: {test.ToUtf8ToDefault()}");

        }
    }
}