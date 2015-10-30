// --------------------------------------------------------------------------------------------------------------------
// <copyright file="StringFunctionTests.cs" company="">
//   
// </copyright>
// <summary>
//   The string function tests.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.Test
{
    #region

    using System;
    using System.Collections.Generic;
    using System.Linq;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    #endregion

    /// <summary>
    /// The string function tests.
    /// </summary>
    [TestClass]
    public class StringFunctionTests
    {
        /// <summary>
        /// The test file name replace.
        /// </summary>
        [TestMethod]
        public void TestFileNameReplace()
        {
            var fileName = @"\\scom-1\c$\mis\WBIS\WBIS\WBIS.LOG";
            Console.WriteLine(fileName.GetFileName());
            Console.WriteLine(fileName.Extension());
            var newFileName = fileName.GetFileName()
                .ToUpper()
                .Replace(
                    fileName.Extension().ToUpper(), 
                    "_" + DateTime.Now.ToString("yyyyMMddHHmmss") + fileName.Extension().ToUpper());
            Console.WriteLine(newFileName);

            Console.WriteLine(@"C\n".Replace(@"\n", "<BR/>"));
        }

        /// <summary>
        /// The arg to value tests.
        /// </summary>
        [TestMethod]
        public void argToValueTests()
        {
            var argString = "/b: b value /c: c value";
            var valDic = new Dictionary<string, string>();

            var allVal = argString.Split('/').ToList();
            foreach (var val in allVal)
            {
                if (val.Split(':').Count() == 2)
                {
                    Console.WriteLine(val);

                    valDic.Add(val.Split(':')[0].Trim(), val.Split(':')[1].Trim());
                }
            }

            foreach (var varList in valDic)
            {
                Console.WriteLine("{0} = '{1}' ", varList.Key, varList.Value);
            }

            string bvalue;

            Console.WriteLine("b: " + valDic["b"]);
            if (valDic.TryGetValue("bLong", out bvalue))
            {
                Console.WriteLine("b: " + bvalue);
            }

            Console.WriteLine("c: " + valDic["c"]);
        }
    }
}