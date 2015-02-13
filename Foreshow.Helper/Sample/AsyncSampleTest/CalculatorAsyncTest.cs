using System;
using AsyncSample;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AsyncSampleTest
{
    [TestClass]
    public class CalculatorAsyncTest
    {
        [TestMethod]
        [TestCategory("Async")]
        public void CallTest()
        {
            var calcAsync = new CalculatorAsync();
            var result = calcAsync.Start(5, n2: 6);
            Console.WriteLine("Result: {0}",result);
        }
    }
}
