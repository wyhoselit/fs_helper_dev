// --------------------------------------------------------------------------------------------------------------------
// <copyright file="OperationStatusTest.cs" company="">
//   
// </copyright>
// <summary>
//   The operation status test.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.Test
{
    #region

    using System;
    using System.IO;

    using Foreshow.Helper.Model;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    #endregion

    /// <summary>
    /// The operation status test.
    /// </summary>
    [TestClass]
    public class OperationStatusTest
    {
        /// <summary>
        /// The operation status exception test.
        /// </summary>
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
                Console.WriteLine(exp.StackTrace.Replace(Environment.NewLine, "##"));
                Console.WriteLine();
                Console.WriteLine();

                Console.WriteLine(exp.InnerException);
            }

            OperationStatus.CreateFromException("Test Exception log.", new Exception());
        }
    }
}