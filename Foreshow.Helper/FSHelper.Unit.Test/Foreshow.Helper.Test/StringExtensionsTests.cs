using System.Configuration;
using System.IO;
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

            Console.WriteLine(Encoding.Default.GetString(Encoding.Default.GetBytes(test)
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

        [TestMethod]
        public void CheckEncodeTest()
        {
            var big5 = Encoding.GetEncoding("big5");
            var utf8 = Encoding.GetEncoding("utf-8");

            Console.WriteLine($"UTF8Encoding.Default = {UTF8Encoding.Default} , Encoding.UTF8 = {Encoding.UTF8} ");

            Console.WriteLine($"Encoding.GetEncoding.big5 = {big5} , Encoding.GetEncoding.UTF8 = {utf8} ");


            Console.WriteLine("Big5 Reading");
            Big5Test(File.ReadAllText("big5.txt"));

            Console.WriteLine("Big5 Reading as UTF8");
            Big5Test(File.ReadAllText("big5.txt", Encoding.UTF8));

            Console.WriteLine("Big5 Reading as Default");
            Big5Test(File.ReadAllText("big5.txt", Encoding.Default));


            Console.WriteLine("Ansii Reading");
            Big5Test(File.ReadAllText("Ansii.txt"));


            var unicodetest = File.ReadAllText("utf8.txt");
            Console.WriteLine($"unicodetest = {unicodetest}");

            var encoder = new UTF8Encoding();
            Console.WriteLine($"unicodetest Utf8Encoding: {encoder.GetString(Encoding.UTF8.GetBytes(unicodetest))}"); ;


        }

        private void Big5Test(string big5test)
        {
            var regex = Regex.Matches(big5test, "�");
            Console.WriteLine($"{big5test}: number of match {regex.Count}");

            Big5Utf8EncodingPrint(big5test);
            Big5Utf8EncodeGetPrint(big5test);
            Big5DefaultEncodePrint(big5test);

            Console.WriteLine("Using big5ConvertUtf8");
            Console.WriteLine(Big5toUtf8Convert(big5test));
        }

        private void Big5Utf8EncodingPrint(string big5test)
        {
            Console.WriteLine("Using UTF8Encoding..");
            var encoder = new UTF8Encoding();

            Console.WriteLine($"big5test test = {big5test}");
            Console.WriteLine($"big5test Encoding.UTF8: {encoder.GetString(Encoding.UTF8.GetBytes(big5test))}");
            Console.WriteLine($"big5test Encoding.Default: {encoder.GetString(Encoding.Default.GetBytes(big5test))}");
            Console.WriteLine($"big5test Encoding.BigEndianUnicode: {encoder.GetString(Encoding.BigEndianUnicode.GetBytes(big5test))}");
            Console.WriteLine($"big5test Encoding.ASCII: {encoder.GetString(Encoding.ASCII.GetBytes(big5test))}");


        }


        private void Big5Utf8EncodeGetPrint(string big5test)
        {
            Console.WriteLine("Using Encode.UTF8.GetString");

            Console.WriteLine($"Encoding.UTF8.GetString(Encoding.UTF8.GetBytes(): {Encoding.UTF8.GetString(Encoding.UTF8.GetBytes(big5test))}");
            Console.WriteLine($"Encoding.UTF8.GetString(Encoding.Default.GetBytes(): {Encoding.UTF8.GetString(Encoding.Default.GetBytes(big5test))}");



            Console.WriteLine($"Encoding.UTF8.GetString(Convert->Encoding.Default.GetBytes(): {Encoding.UTF8.GetString(Encoding.Convert(Encoding.Default, Encoding.UTF8, Encoding.Default.GetBytes(big5test)))}");
        }

        private void Big5DefaultEncodePrint(string big5test)
        {

            Console.WriteLine("Using Encode.Default.GetString");
            Console.WriteLine($"Encoding.Default.GetString(Encoding.Default.GetBytes(): {Encoding.Default.GetString(Encoding.Default.GetBytes(big5test))}");
        }

        public string Big5toUtf8Convert(string big5String)
        {
            Encoding big5 = Encoding.GetEncoding("big5");
            Encoding utf8 = Encoding.GetEncoding("utf-8");

            // convert string to bytes
            byte[] big5Bytes = big5.GetBytes(big5String);

            // convert encoding from big5 to utf8
            byte[] utf8Bytes = Encoding.Convert(big5, utf8, big5Bytes);

            char[] utf8Chars = new char[utf8.GetCharCount(utf8Bytes, 0, utf8Bytes.Length)];
            utf8.GetChars(utf8Bytes, 0, utf8Bytes.Length, utf8Chars, 0);

            return new string(utf8Chars);
        }
        [TestMethod]
        public void StringFilterWithRegTest()
        {
            bool result;
            //System.ArgumentException: parsing "pingmachine\" - Illegal \ at end of pattern.
            result = "SQL Server down time @D02403-NDFT-DB4".StringFilter(@"pingmachine !response", " ");
            Assert.AreEqual(false, result);


            //            [2018-11-02 16:08:53,725]
            //        [14](:0) [ERROR]
            //        Foreshow.Helper.StringExtensions - StringFilter: v=Microsoft.SystemCenter.DataWarehouseSynchronizationService:edd84d6d-86b1-4b2f-9213-36b197022b36 filter = WIN - 6KNPEI7O8LG;SQL Server:WIN-6KNPEI7O8LG;AMAdmin_GreyMachines<Server Availability - Unresponsive agents on WIN-6KNPEI7O8LG\QDB>; splitby=
            //System.ArgumentException: parsing "WIN-6KNPEI7O8LG;SQL Server:WIN-6KNPEI7O8LG;AMAdmin_GreyMachines <Server Availability - Unresponsive agents on WIN-6KNPEI7O8LG\QDB>;" - Unrecognized escape sequence \Q.


            result = @"WIN-6KNPEI7O8LG;SQL Server:WIN-6KNPEI7O8LG;AMAdmin_GreyMachines <Server Availability - Unresponsive agents on WIN-6KNPEI7O8LG\QDB>;".StringFilter(@"WIN-6KNPEI7O8LG;SQL Server:WIN-6KNPEI7O8LG;AMAdmin_GreyMachines <Server Availability - Unresponsive agents on WIN-6KNPEI7O8LG\QDB>;");
            Assert.AreEqual(true, result);

            //            [2018-11-02 15:57:34,904]
            //        [7](:0) [ERROR]
            //        Foreshow.Helper.StringExtensions - StringFilter: v=D02403-NDFT-DB1;WindowsOS:D02403-NDFT-DB1;NT_DiskSpace<Ldsk: C: USED>;MB filter = WIN - 6KNPEI7O8LG;D02403-NDFT-DB2;WindowsOS:WIN-6KNPEI7O8LG;PIng_General_PingMachine[DB. < PingMachine D02403 - NDFT - DB2 >; splitby=
            //System.ArgumentException: parsing "WIN-6KNPEI7O8LG;D02403-NDFT-DB2;WindowsOS:WIN-6KNPEI7O8LG;PIng_General_PingMachine[DB. <PingMachine D02403-NDFT-DB2>;" - Unterminated[] set.

            result = "D02403-NDFT-DB1;WindowsOS:D02403-NDFT-DB1;NT_DiskSpace<Ldsk: C: USED>;MB".StringFilter(@"WIN-6KNPEI7O8LG;Response Time: D02403-NDFT-DB1;WindowsOS:WIN-6KNPEI7O8LG;PIng_General_PingMachine[DB] <PingMachine Response Time: D02403-NDFT-DB1>;");
            Assert.AreEqual(false, result);


        }

        [TestMethod]
        public void SpliteQuoteSplitbyTest()
        {
            var input = "No output" +
                    "|Connection refused" +
                    "|timeout" +
                    "|timed out";
            var splitby = "|";
            var replace = new[] { '"', '\'' };
            var splitEscape = Regex.Escape(splitby);
            var pattern = @"[\""'].+?[\""']|[^" + splitby + "]+";
            var partsMatch =
                Regex.Matches(input, pattern);
            var partsCast = partsMatch
                    .Cast<Match>()
                    ;
            var partsselect = partsCast
                    .Select(m => m.Value.Trim(replace));
            var partsresult = partsselect
                    .ToList();
            partsresult.ForEach(Console.WriteLine);

        }

        [TestMethod()]
        public void StringToBinaryTest()
        {
            var test = "ç³»çµ±çµ„-EBPP-12";
            Encoding iso = Encoding.GetEncoding("ISO-8859-1");
            Encoding utf8 = Encoding.UTF8;
            byte[] utfBytes = utf8.GetBytes(test);
            byte[] isoBytes = Encoding.Convert(utf8, iso, utfBytes);
            string msg = iso.GetString(isoBytes);


            //var dbEnc = Encoding.UTF8;
            //var uniEnc = Encoding.Unicode;
            //byte[] dbBytes = dbEnc.GetBytes(test);
            //byte[] uniBytes = Encoding.Convert(dbEnc, uniEnc, dbBytes);
            //string msg = uniEnc.GetString(uniBytes);
            Console.WriteLine($"{test} = {msg}");

            Console.WriteLine($"{test}.IsoToUtf8() = {test.IsoToUtf8()}");
            //https://stackoverflow.com/questions/1922199/c-sharp-convert-string-from-utf-8-to-iso-8859-1-latin1-h
        }
    }
}