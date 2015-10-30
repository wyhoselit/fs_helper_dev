// --------------------------------------------------------------------------------------------------------------------
// <copyright file="StringCipherTests.cs" company="">
//   
// </copyright>
// <summary>
//   The string cipher tests.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.Tests
{
    #region

    using System;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    #endregion

    /// <summary>
    /// The string cipher tests.
    /// </summary>
    [TestClass()]
    public class StringCipherTests
    {
        /// <summary>
        /// The encrypt test.
        /// </summary>
        [TestMethod()]
        public void EncryptTest()
        {
            var password = "foreshow97417849";
            var passcode = "97417849";

            var encrypt = password.Encrypt(passcode);
            Assert.AreEqual(password, encrypt.Decrypt(passcode));

            Console.WriteLine(password.Encrypt(passcode));
            Console.WriteLine(encrypt.Decrypt(passcode));
        }

        /// <summary>
        /// The encrypt without passcode test.
        /// </summary>
        [TestMethod()]
        public void EncryptWithoutPasscodeTest()
        {
            var password = "foreshow97417849";

            var encrypt = password.Encrypt();
            Assert.AreEqual(password, encrypt.Decrypt());

            Console.WriteLine(password.Encrypt());
            Console.WriteLine(encrypt.Decrypt());
        }
    }
}