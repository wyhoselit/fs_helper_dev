using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper.Communication.Every8d;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace Foreshow.Helper.Communication.Every8d.Tests
{
    [TestClass()]
    public class Every8DAccesserTests
    {
        [TestMethod()]
        public void SendSmsTest()
        {
            var username = "0958189451";
            var password = "9ol.&UJM";
            var mobile = "0912439581";
            var subject = "Test Every8D";
            var message = "測試Every8D簡訊" +DateTime.Now.ToString("yyyyMMdd HHmm");
            try
            {
                using (var every8DHelper = Every8DAccesser.Access(username, password))
                {
                    
                        var optStatus = every8DHelper.SendSms(subject, message, mobile);
                        Assert.AreEqual(true, optStatus.Status);
                        Console.WriteLine("Message: " + optStatus.Message);
                    
                }
            }
            catch (Exception exp)
            {
                Console.WriteLine(exp.Message);
            }
            
        }
    }
}
