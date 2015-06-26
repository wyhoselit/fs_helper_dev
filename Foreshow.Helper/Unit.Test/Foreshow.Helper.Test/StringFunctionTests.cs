using System;
using System.CodeDom;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Foreshow.Helper.Test
{
    [TestClass]
    public class StringFunctionTests
    {
        [TestMethod]
        public void TestFileNameReplace()
        {
            var fileName = @"\\scom-1\c$\mis\WBIS\WBIS\WBIS.LOG";
            Console.WriteLine(fileName.GetFileName());
            Console.WriteLine(fileName.Extension());
            var newFileName = fileName.GetFileName().ToUpper().Replace(fileName.Extension().ToUpper()
                , "_" + DateTime.Now.ToString("yyyyMMddHHmmss") + fileName.Extension().ToUpper()
                );
            Console.WriteLine(newFileName);
            
            Console.WriteLine(@"C\n".Replace(@"\n" , "<BR/>") );
        }
        [TestMethod]
        public void argToValueTests()
        {
            var argString = "/b: b value /c: c value";
            Dictionary<string,string> valDic = new Dictionary<string, string>();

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
                Console.WriteLine("{0} = '{1}' ",varList.Key, varList.Value);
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
