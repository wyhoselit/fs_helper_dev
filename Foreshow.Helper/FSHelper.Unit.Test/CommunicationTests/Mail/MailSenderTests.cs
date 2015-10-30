// --------------------------------------------------------------------------------------------------------------------
// <copyright file="MailSenderTests.cs" company="">
//   
// </copyright>
// <summary>
//   The mail sender tests.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.Communication.Mail.Tests
{
    #region

    using System;
    using System.Linq;
    using System.Net.Mail;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    #endregion

    /// <summary>
    /// The mail sender tests.
    /// </summary>
    [TestClass]
    public class MailSenderTests
    {
        /// <summary>
        /// The mail sender test.
        /// </summary>
        [TestMethod]
        public void MailSenderTest()
        {
            try
            {
                var smtpServer = "foreshow.com.tw";
                var username = string.Empty;
                var password = string.Empty;

                var mailSenderSettings = new MailSenderSettings(smtpServer, 25, username, password);
                IMailSender mailSender = new MailSender(mailSenderSettings);

                var mailMessage = new MailMessage(
                    "slowhand_huang@foreshow.com.tw", 
                    "slowhand_huang@foreshow.com.tw", 
                    "Test Mail Sender", 
                    "Hello, Now: {0}".FormatString(DateTime.Now.ToString("yyyy-mm-dd HH:mm:ss")));
                mailSender.Send(mailMessage);

                mailSender.Send(
                    "slowhand_huang@foreshow.com.tw", 
                    "slowhand_huang@foreshow.com.tw", 
                    "Test Mail Attach", 
                    "Hello, Now: {0}".FormatString(DateTime.Now.ToString("yyyy-mm-dd HH:mm:ss")), 
                    @"F:\Temp\unlock.txt;F:\Temp\Log\A20150413.1541+0800-20150413.1541+0800_timeseriesraw.csv".Split(
                        ";"));
            }
            catch (Exception exp)
            {
                Console.WriteLine(exp.Message);
                Assert.Fail();
            }
        }

        /// <summary>
        /// The mail sender attach test.
        /// </summary>
        [TestMethod]
        public void MailSenderAttachTest()
        {
            try
            {
                var smtpServer = "foreshow.com.tw";
                var username = string.Empty;
                var password = string.Empty;

                var mailSenderSettings = new MailSenderSettings(smtpServer, 25, username, password);
                IMailSender mailSender = new MailSender(mailSenderSettings);

                // var attachList = null;
                var mailFrom = "slowhand_huang@foreshow.com.tw";
                var mailTo = "slowhand_huang@foreshow.com.tw";
                var subject = "Test from Test";
                var body = "Body";
                mailSender.Send(
                    mailFrom, 
                    mailTo.Split(';').ToList(), 
                    subject, 
                    body + "\n" + DateTime.Now.ToString("MMMM/dd HH:mm:ss"), 
                    string.Empty.Split(';').ToList());
            }
            catch (Exception exp)
            {
                Console.WriteLine(exp.Message);
                Assert.Fail();
            }
        }
    }
}