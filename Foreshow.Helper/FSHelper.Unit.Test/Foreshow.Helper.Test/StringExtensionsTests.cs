using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace Foreshow.Helper.Tests
{
    [TestClass()]
    public class StringExtensionsTests
    {
        [TestMethod()]
        public void JoinFormatTest()
        {
            var test = "Test1;Test2;Test3;Test4;".Split(';');

            Console.WriteLine(
                test
                .JoinFormat(",", "'{0}'")
                );
        }
    }
}
