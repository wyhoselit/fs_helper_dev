// --------------------------------------------------------------------------------------------------------------------
// <copyright file="MailSender.cs" company="">
//   
// </copyright>
// <summary>
//   The mail sender.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.Communication.Mail
{
    #region

    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Net.Mail;
    using System.Reflection;
    using System.Text;

    using log4net;

    #endregion

    /// <summary>
    /// The mail sender.
    /// </summary>
    public class MailSender : IMailSender
    {
        /// <summary>
        /// The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// The _default instance.
        /// </summary>
        private static IMailSender _defaultInstance;

        /// <summary>
        /// The _anti span pool.
        /// </summary>
        private readonly Dictionary<string, DateTime> _antiSpanPool = new Dictionary<string, DateTime>();

        /// <summary>
        /// The _locker.
        /// </summary>
        private readonly object _locker = new object();

        /// <summary>
        /// The _smtp client.
        /// </summary>
        private SmtpClient _smtpClient;

        /// <summary>
        /// Initializes a new instance of the <see cref="MailSender"/> class.
        /// </summary>
        /// <param name="confSectionName">
        /// The conf section name.
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// </exception>
        public MailSender(string confSectionName = "MailSenderSettings")
        {
            Logger.Debug("MailSender: get Setting From " + confSectionName);

            if (confSectionName.IsEmpty())
            {
                Logger.Error("No MailSenderSettings Define");
                throw new ArgumentNullException("confSectionName");
            }

            Settings = new MailSenderSettings(confSectionName);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MailSender"/> class.
        /// </summary>
        /// <param name="mailSenderSettings">
        /// The mail sender settings.
        /// </param>
        public MailSender(IMailSenderSettings mailSenderSettings)
        {
            Settings = mailSenderSettings;
        }

        /// <summary>
        /// Gets or sets the default.
        /// </summary>
        /// <exception cref="ArgumentException">
        /// </exception>
        public static IMailSender Default
        {
            get
            {
                return _defaultInstance ?? (_defaultInstance = new MailSender());
            }

            set
            {
                if (value == null)
                {
                    throw new ArgumentException("value");
                }

                _defaultInstance = value;
            }
        }

        /// <summary>
        /// Gets the settings.
        /// </summary>
        public IMailSenderSettings Settings { get; private set; }

        /// <summary>
        /// Gets the smtp client.
        /// </summary>
        public SmtpClient SmtpClient
        {
            get
            {
                lock (_locker)
                {
                    if (_smtpClient.IsNotNull())
                    {
                        return _smtpClient;
                    }

                    _smtpClient = new SmtpClient(Settings.SmtpServer, Settings.SmtpServerPort)
                                      {
                                          EnableSsl =
                                              Settings
                                              .EnableSsl
                                      };
                    if (Settings.SmtpUserName.IsEmpty())
                    {
                        return _smtpClient;
                    }

                    _smtpClient.UseDefaultCredentials = false;
                    _smtpClient.Credentials = new NetworkCredential(Settings.SmtpUserName, Settings.SmtpPassword);
                }

                return SmtpClient;
            }
        }

        /// <summary>
        /// The send.
        /// </summary>
        /// <param name="client">
        /// The client.
        /// </param>
        /// <param name="mailMessage">
        /// The mail message.
        /// </param>
        /// <param name="bodyForAntiSpam">
        /// The body for anti spam.
        /// </param>
        public void Send(SmtpClient client, MailMessage mailMessage, string bodyForAntiSpam = null)
        {
            lock (_locker)
            {
                if (CheckAntiSpamPool(bodyForAntiSpam ?? mailMessage.Body))
                {
                    return;
                }

                client.Send(mailMessage);
            }
        }

        /// <summary>
        /// The send.
        /// </summary>
        /// <param name="mailMessage">
        /// The mail message.
        /// </param>
        /// <param name="bodyForAntiSpam">
        /// The body for anti spam.
        /// </param>
        public void Send(MailMessage mailMessage, string bodyForAntiSpam = null)
        {
            Send(SmtpClient, mailMessage, bodyForAntiSpam);
        }

        /// <summary>
        /// The send.
        /// </summary>
        /// <param name="client">
        /// The client.
        /// </param>
        /// <param name="from">
        /// The from.
        /// </param>
        /// <param name="to">
        /// The to.
        /// </param>
        /// <param name="subject">
        /// The subject.
        /// </param>
        /// <param name="body">
        /// The body.
        /// </param>
        /// <param name="bodyForAntiSpam">
        /// The body for anti spam.
        /// </param>
        /// <param name="attachments">
        /// The attachments.
        /// </param>
        public void Send(
            SmtpClient client, 
            string from, 
            string to, 
            string subject, 
            string body, 
            string bodyForAntiSpam = null, 
            params Attachment[] attachments)
        {
            lock (_locker)
            {
                if (CheckAntiSpamPool(bodyForAntiSpam ?? body))
                {
                    return;
                }

                var mm = new MailMessage(from, to, subject, body)
                             {
                                 BodyEncoding = Encoding.UTF8, 
                                 IsBodyHtml = true, 
                                 DeliveryNotificationOptions =
                                     DeliveryNotificationOptions.OnFailure, 
                             };
                if (attachments.Any())
                {
                    foreach (var attachment in attachments)
                    {
                        mm.Attachments.Add(attachment);
                    }
                }

                Logger.Info("Send to: " + mm.To);
                Logger.Info("Send Title: " + mm.Subject);
                Logger.Info("Number of Attach: " + attachments.Count());

                client.Send(mm);
            }
        }

        /// <summary>
        /// The send.
        /// </summary>
        /// <param name="from">
        /// The from.
        /// </param>
        /// <param name="to">
        /// The to.
        /// </param>
        /// <param name="subject">
        /// The subject.
        /// </param>
        /// <param name="body">
        /// The body.
        /// </param>
        /// <param name="bodyForAntiSpam">
        /// The body for anti spam.
        /// </param>
        /// <param name="attachments">
        /// The attachments.
        /// </param>
        public void Send(
            string from, 
            string to, 
            string subject, 
            string body, 
            string bodyForAntiSpam = null, 
            params Attachment[] attachments)
        {
            Send(SmtpClient, from, to, subject, body, bodyForAntiSpam, attachments);
        }

        /// <summary>
        /// The send.
        /// </summary>
        /// <param name="from">
        /// The from.
        /// </param>
        /// <param name="to">
        /// The to.
        /// </param>
        /// <param name="subject">
        /// The subject.
        /// </param>
        /// <param name="body">
        /// The body.
        /// </param>
        /// <param name="attachments">
        /// The attachments.
        /// </param>
        /// <param name="bodyForAntiSpam">
        /// The body for anti spam.
        /// </param>
        public void Send(
            string from, 
            string to, 
            string subject, 
            string body, 
            IList<string> attachments, 
            string bodyForAntiSpam = null)
        {
            attachments = attachments.IsNull() ? new List<string>() : attachments;
            Send(SmtpClient, from, to, subject, body, bodyForAntiSpam, attachments.ToAttachments());
        }

        /// <summary>
        /// Sends e-mail to multiple recipients in an email.
        /// </summary>
        /// <param name="client">
        /// The client.
        /// </param>
        /// <param name="fromMailAddress">
        /// From mail address.
        /// </param>
        /// <param name="addresses">
        /// The addresses.
        /// </param>
        /// <param name="subject">
        /// The subject.
        /// </param>
        /// <param name="body">
        /// The body.
        /// </param>
        /// <param name="bodyForAntiSpam">
        /// The body for anti spam.
        /// </param>
        /// <param name="attachments">
        /// The attachments.
        /// </param>
        /// <exception cref="System.NotImplementedException">
        /// </exception>
        public void Send(
            SmtpClient client, 
            string fromMailAddress, 
            IList<string> addresses, 
            string subject, 
            string body, 
            string bodyForAntiSpam = null, 
            params Attachment[] attachments)
        {
            if (!addresses.Any())
            {
                return;
            }

            lock (_locker)
            {
                if (CheckAntiSpamPool(bodyForAntiSpam ?? body))
                {
                    return;
                }

                var mm = new MailMessage
                             {
                                 From = new MailAddress(fromMailAddress), 
                                 Subject = subject, 
                                 Body = body, 
                                 BodyEncoding = Encoding.UTF8, 
                                 IsBodyHtml = true, 
                                 DeliveryNotificationOptions = DeliveryNotificationOptions.OnFailure
                             };

                if (attachments.IsNotNull() && attachments.Any())
                {
                    foreach (var attachment in attachments)
                    {
                        mm.Attachments.Add(attachment);
                    }
                }

                foreach (var recipients in addresses)
                {
                    mm.To.Add(recipients);
                }

                Logger.Info("Send Multi to: " + mm.To);
                Logger.Info("Send Title: " + mm.Subject);
                Logger.Info("Number of Attach: " + attachments.Count());

                client.Send(mm);
            }
        }

        /// <summary>
        /// The send.
        /// </summary>
        /// <param name="fromMailAddress">
        /// The from mail address.
        /// </param>
        /// <param name="addresses">
        /// The addresses.
        /// </param>
        /// <param name="subject">
        /// The subject.
        /// </param>
        /// <param name="body">
        /// The body.
        /// </param>
        /// <param name="bodyForAntiSpam">
        /// The body for anti spam.
        /// </param>
        /// <param name="attachments">
        /// The attachments.
        /// </param>
        public void Send(
            string fromMailAddress, 
            IList<string> addresses, 
            string subject, 
            string body, 
            string bodyForAntiSpam = null, 
            params Attachment[] attachments)
        {
            Send(SmtpClient, fromMailAddress, addresses, subject, body, bodyForAntiSpam, attachments);
        }

        /// <summary>
        /// The send.
        /// </summary>
        /// <param name="fromMailAddress">
        /// The from mail address.
        /// </param>
        /// <param name="addresses">
        /// The addresses.
        /// </param>
        /// <param name="subject">
        /// The subject.
        /// </param>
        /// <param name="body">
        /// The body.
        /// </param>
        /// <param name="attachments">
        /// The attachments.
        /// </param>
        /// <param name="bodyForAntiSpam">
        /// The body for anti spam.
        /// </param>
        public void Send(
            string fromMailAddress, 
            IList<string> addresses, 
            string subject, 
            string body, 
            IList<string> attachments, 
            string bodyForAntiSpam = null)
        {
            attachments = attachments.IsNull() ? new List<string>() : attachments;
            Send(SmtpClient, fromMailAddress, addresses, subject, body, bodyForAntiSpam, attachments.ToAttachments());
        }

        /// <summary>
        /// The send.
        /// </summary>
        /// <param name="client">
        /// The client.
        /// </param>
        /// <param name="fromMailAddress">
        /// The from mail address.
        /// </param>
        /// <param name="addresses">
        /// The addresses.
        /// </param>
        /// <param name="ccAddresses">
        /// The cc addresses.
        /// </param>
        /// <param name="subject">
        /// The subject.
        /// </param>
        /// <param name="body">
        /// The body.
        /// </param>
        /// <param name="bodyForAntiSpam">
        /// The body for anti spam.
        /// </param>
        /// <param name="attachments">
        /// The attachments.
        /// </param>
        public void Send(
            SmtpClient client, 
            string fromMailAddress, 
            IList<string> addresses, 
            IList<string> ccAddresses, 
            string subject, 
            string body, 
            string bodyForAntiSpam = null, 
            params Attachment[] attachments)
        {
            if (!addresses.Any())
            {
                return;
            }

            lock (_locker)
            {
                if (CheckAntiSpamPool(bodyForAntiSpam ?? body))
                {
                    return;
                }

                var mm = new MailMessage
                             {
                                 From = new MailAddress(fromMailAddress), 
                                 Subject = subject, 
                                 BodyEncoding = Encoding.UTF8, 
                                 IsBodyHtml = true, 
                                 Body = body, 
                                 DeliveryNotificationOptions = DeliveryNotificationOptions.OnFailure
                             };
                foreach (var address in addresses)
                {
                    mm.To.Add(address);
                }

                foreach (var ccAddress in ccAddresses)
                {
                    mm.CC.Add(ccAddress);
                }

                if (attachments.Any())
                {
                    foreach (var attachment in attachments)
                    {
                        mm.Attachments.Add(attachment);
                    }
                }

                Logger.Info("Send cc to: " + mm.To);
                Logger.Info("Send Title: " + mm.Subject);
                Logger.Info("Number of Attach: " + attachments.Count());

                client.Send(mm);
            }
        }

        /// <summary>
        /// The send.
        /// </summary>
        /// <param name="fromMailAddress">
        /// The from mail address.
        /// </param>
        /// <param name="addresses">
        /// The addresses.
        /// </param>
        /// <param name="ccAddresses">
        /// The cc addresses.
        /// </param>
        /// <param name="subject">
        /// The subject.
        /// </param>
        /// <param name="body">
        /// The body.
        /// </param>
        /// <param name="bodyForAntiSpam">
        /// The body for anti spam.
        /// </param>
        /// <param name="attachments">
        /// The attachments.
        /// </param>
        public void Send(
            string fromMailAddress, 
            IList<string> addresses, 
            IList<string> ccAddresses, 
            string subject, 
            string body, 
            string bodyForAntiSpam = null, 
            params Attachment[] attachments)
        {
            Send(SmtpClient, fromMailAddress, addresses, ccAddresses, subject, body, bodyForAntiSpam, attachments);
        }

        /// <summary>
        /// The send.
        /// </summary>
        /// <param name="fromMailAddress">
        /// The from mail address.
        /// </param>
        /// <param name="addresses">
        /// The addresses.
        /// </param>
        /// <param name="ccAddresses">
        /// The cc addresses.
        /// </param>
        /// <param name="subject">
        /// The subject.
        /// </param>
        /// <param name="body">
        /// The body.
        /// </param>
        /// <param name="attachments">
        /// The attachments.
        /// </param>
        /// <param name="bodyForAntiSpam">
        /// The body for anti spam.
        /// </param>
        public void Send(
            string fromMailAddress, 
            IList<string> addresses, 
            IList<string> ccAddresses, 
            string subject, 
            string body, 
            IList<string> attachments, 
            string bodyForAntiSpam = null)
        {
            attachments = attachments.IsNull() ? new List<string>() : attachments;
            Send(
                SmtpClient, 
                fromMailAddress, 
                addresses, 
                ccAddresses, 
                subject, 
                body, 
                bodyForAntiSpam, 
                attachments.ToAttachments());
        }

        /// <summary>
        /// The send separately.
        /// </summary>
        /// <param name="client">
        /// The client.
        /// </param>
        /// <param name="fromMailAddress">
        /// The from mail address.
        /// </param>
        /// <param name="addresses">
        /// The addresses.
        /// </param>
        /// <param name="subject">
        /// The subject.
        /// </param>
        /// <param name="body">
        /// The body.
        /// </param>
        /// <param name="bodyForAntiSpam">
        /// The body for anti spam.
        /// </param>
        /// <param name="attachments">
        /// The attachments.
        /// </param>
        public void SendSeparately(
            SmtpClient client, 
            string fromMailAddress, 
            IList<string> addresses, 
            string subject, 
            string body, 
            string bodyForAntiSpam = null, 
            params Attachment[] attachments)
        {
            foreach (var address in addresses)
            {
                Send(client, fromMailAddress, address, subject, body, bodyForAntiSpam, attachments);
            }
        }

        /// <summary>
        /// The send separately.
        /// </summary>
        /// <param name="fromMailAddress">
        /// The from mail address.
        /// </param>
        /// <param name="addresses">
        /// The addresses.
        /// </param>
        /// <param name="subject">
        /// The subject.
        /// </param>
        /// <param name="body">
        /// The body.
        /// </param>
        /// <param name="bodyForAntiSpam">
        /// The body for anti spam.
        /// </param>
        /// <param name="attachments">
        /// The attachments.
        /// </param>
        public void SendSeparately(
            string fromMailAddress, 
            IList<string> addresses, 
            string subject, 
            string body, 
            string bodyForAntiSpam = null, 
            params Attachment[] attachments)
        {
            SendSeparately(SmtpClient, fromMailAddress, addresses, subject, body, bodyForAntiSpam, attachments);
        }

        /// <summary>
        /// The send separately.
        /// </summary>
        /// <param name="fromMailAddress">
        /// The from mail address.
        /// </param>
        /// <param name="addresses">
        /// The addresses.
        /// </param>
        /// <param name="subject">
        /// The subject.
        /// </param>
        /// <param name="body">
        /// The body.
        /// </param>
        /// <param name="attachments">
        /// The attachments.
        /// </param>
        /// <param name="bodyForAntiSpam">
        /// The body for anti spam.
        /// </param>
        public void SendSeparately(
            string fromMailAddress, 
            IList<string> addresses, 
            string subject, 
            string body, 
            IList<string> attachments, 
            string bodyForAntiSpam = null)
        {
            attachments = attachments.IsNull() ? new List<string>() : attachments;
            SendSeparately(
                SmtpClient, 
                fromMailAddress, 
                addresses, 
                subject, 
                body, 
                bodyForAntiSpam, 
                attachments.ToAttachments());
        }

        /// <summary>
        /// The check anti spam pool.
        /// </summary>
        /// <param name="messageBody">
        /// The message body.
        /// </param>
        /// <returns>
        /// The <see cref="bool"/>.
        /// </returns>
        private bool CheckAntiSpamPool(string messageBody)
        {
            if (!Settings.AntiSpamMessagesPoolOn || messageBody.IsEmpty())
            {
                return false;
            }

            var iTemsToRemove =
                _antiSpanPool.Where(i => (DateTime.Now - i.Value).TotalMinutes > Settings.AntiSpamPoolMessageLifeTime)
                    .Select(s => s.Key)
                    .ToList();
            foreach (var item   in iTemsToRemove)
            {
                _antiSpanPool.Remove(item);
            }

            Logger.Debug("CheckAntiSpamPool");
            if (_antiSpanPool.ContainsKey(messageBody))
            {
                Logger.Info("CheckAntiSpamPool: in antiSpanPool");
                return true;
            }

            _antiSpanPool.Add(messageBody, DateTime.Now);
            return false;
        }
    }
}