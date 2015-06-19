using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper.Communication.Mail;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace Foreshow.Helper.Communication.Mail.Tests
{
    [TestClass()]
    public class MailSenderTests
    {
        [TestMethod()]
        public void MailSenderTest()
        {
            try
            {
                var smtpServer = "foreshow.com.tw";
                var username = "";
                var password = "";

                var mailSenderSettings = new MailSenderSettings(smtpServer, 25
                    , username, password);
                IMailSender mailSender = new MailSender(mailSenderSettings);

                var mailMessage = new MailMessage(
                    "slowhand_huang@foreshow.com.tw"
                    , "slowhand_huang@foreshow.com.tw"
                    , "Test Mail Sender"
                    , "Hello, Now: {0}".FormatString(DateTime.Now.ToString("yyyy-mm-dd HH:mm:ss")));
                mailSender.Send(mailMessage);

                mailSender.Send("slowhand_huang@foreshow.com.tw",
                    "slowhand_huang@foreshow.com.tw",
                    "Test Mail Attach"
                    , "Hello, Now: {0}".FormatString(DateTime.Now.ToString("yyyy-mm-dd HH:mm:ss")),
                    @"F:\Temp\unlock.txt;F:\Temp\Log\A20150413.1541+0800-20150413.1541+0800_timeseriesraw.csv".Split(";")
                    );
            }
            catch (Exception exp)
            {
                Console.WriteLine(exp.Message);
                Assert.Fail();
            }
            
        }
    }
}
