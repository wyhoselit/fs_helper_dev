// --------------------------------------------------------------------------------------------------------------------
// <copyright file="Every8DAccesserTests.cs" company="">
//   
// </copyright>
// <summary>
//   The every 8 d accesser tests.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.Communication.Every8d.Tests
{
    #region

    using System;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    #endregion

    /// <summary>
    /// The every 8 d accesser tests.
    /// </summary>
    [TestClass]
    public class Every8DAccesserTests
    {
        /// <summary>
        /// The _password.
        /// </summary>
        private string _password = "pwcn";

        /// <summary>
        /// The _username.
        /// </summary>
        private string _username = "0958189451";

        /// <summary>
        /// The send sms test.
        /// </summary>
        [TestMethod]
        public void SendSmsTest()
        {
            var mobile = "0912439581";
            var subject = "Test Every8D";
            var message = "測試Every8D簡訊 " + DateTime.Now.ToString("yyyyMMdd HHmm");
            try
            {
                using (var every8DHelper = Every8DAccesser.Access(_username, _password))
                {
                    var credit = every8DHelper.GetCredit();
                    Assert.IsTrue(credit > 0);
                    Console.WriteLine("Credit: " + credit);
                    var optStatus = every8DHelper.SendSms(subject, message, mobile);
                    Assert.AreEqual(true, optStatus.Status);
                    Console.WriteLine("Message: " + optStatus.Message);
                    credit = every8DHelper.GetCredit();
                    Assert.IsTrue(credit > 0, "The Credit was not greater than zero");
                    Console.WriteLine("Credit: " + credit);
                }
            }
            catch (Exception exp)
            {
                Console.WriteLine(exp.Message);
            }
        }

        /// <summary>
        /// The get credit test.
        /// </summary>
        [TestMethod]
        public void GetCreditTest()
        {
            try
            {
                using (var every8D = Every8DAccesser.Access(_username, _password))
                {
                    var credit = every8D.GetCredit();
                    Assert.IsTrue(credit > 0);
                    Console.WriteLine("Credit: " + credit);
                }
            }
            catch (Exception exp)
            {
                Console.WriteLine("Every8D Error");
                Console.WriteLine(exp.Message);
                throw;
            }
        }
    }
}