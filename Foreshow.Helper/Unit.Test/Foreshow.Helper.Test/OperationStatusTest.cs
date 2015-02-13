using System;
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
            OperationStatus.CreateFromException("Test Exception log.", new Exception());
        }
    }
}
