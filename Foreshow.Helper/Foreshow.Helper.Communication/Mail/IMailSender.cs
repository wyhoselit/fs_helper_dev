#region

using System.Collections.Generic;
using System.Net.Mail;

#endregion

namespace Foreshow.Helper.Communication.Mail
{
    public interface IMailSender : IHideObjectMembers
    {
        IMailSenderSettings Settings { get; }

        /// <summary>
        ///     Gets the current SMTP client.
        /// </summary>
        /// <value>
        ///     The SMP client.
        /// </value>
        SmtpClient SmtpClient { get; }

        void Send(SmtpClient client
            , MailMessage mailMessage
            , string bodyForAntiSpam = null);

        void Send(MailMessage mailMessage
            , string bodyForAntiSpam = null);

        void Send(SmtpClient client
            , string from, string to
            , string subject, string body
            , string bodyForAntiSpam = null,
            params Attachment[] attachments);

        void Send(string from, string to
            , string subject, string body
            , string bodyForAntiSpam = null,
            params Attachment[] attachments);

        void Send(SmtpClient client
            , string fromMailAddress, IList<string> addresses
            , string subject, string body
            , string bodyForAntiSpam = null
            , params Attachment[] attachments);

        void Send(string fromMailAddress, IList<string> addresses
            , string subject, string body,
            string bodyForAntiSpam = null
            , params Attachment[] attachments);

        void Send(SmtpClient client
            , string fromMailAddress, IList<string> addresses
            , IList<string> ccAddresses
            , string subject, string body
            , string bodyForAntiSpam = null
            , params Attachment[] attachments);

        void Send(string fromMailAddress
            , IList<string> addresses
            , IList<string> ccAddresses
            , string subject, string body
            , string bodyForAntiSpam = null
            , params Attachment[] attachments);


        void SendSeparately(SmtpClient client
            , string fromMailAddress
            , IList<string> addresses
            , string subject, string body
            , string bodyForAntiSpam = null,
            params Attachment[] attachments);

        void SendSeparately(string fromMailAddress
            , IList<string> addresses
            , string subject, string body
            , string bodyForAntiSpam = null, params Attachment[] attachments);

        void Send(string fromMailAddress, IList<string> addresses, string subject, string body,
            IList<string> attachments,
            string bodyForAntiSpam = null);

        void Send(string from, string to,
            string subject, string body,
            IList<string> attachments,
            string bodyForAntiSpam = null);

        void Send(string fromMailAddress
            , IList<string> addresses
            , IList<string> ccAddresses, string subject,
            string body, IList<string> attachments,
            string bodyForAntiSpam = null);
    }
}