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
    public class StringCipherTests
    {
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
