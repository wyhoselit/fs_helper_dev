using System;
using System.IO;
using Foreshow.Helper.Model;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Foreshow.Helper.Test
{
    [TestClass]
    public class OperationStatusTest
    {
        [TestMethod]
        [TestCategory("Helper.OperationStatus")]
        [Ignore]
        public void OperationStatusExceptionTest()
        {
            try
            {
                File.OpenRead(@"djksdfew");
            }
            catch (Exception exp)
            {
                Console.WriteLine(exp.Message);
                Console.WriteLine();
                Console.WriteLine(exp.StackTrace.Replace(Environment.NewLine, "##")); Console.WriteLine();
                Console.WriteLine();
                
                Console.WriteLine(exp.InnerException);
            }
            
            

            OperationStatus.CreateFromException("Test Exception log.", new Exception());
        }
    }
}
