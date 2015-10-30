// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IMailSender.cs" company="">
//   
// </copyright>
// <summary>
//   The MailSender interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.Communication.Mail
{
    #region

    using System.Collections.Generic;
    using System.Net.Mail;

    #endregion

    /// <summary>
    /// The MailSender interface.
    /// </summary>
    public interface IMailSender : IHideObjectMembers
    {
        /// <summary>
        /// Gets the settings.
        /// </summary>
        IMailSenderSettings Settings { get; }

        /// <summary>
        ///     Gets the current SMTP client.
        /// </summary>
        /// <value>
        ///     The SMP client.
        /// </value>
        SmtpClient SmtpClient { get; }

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
        void Send(SmtpClient client, MailMessage mailMessage, string bodyForAntiSpam = null);

        /// <summary>
        /// The send.
        /// </summary>
        /// <param name="mailMessage">
        /// The mail message.
        /// </param>
        /// <param name="bodyForAntiSpam">
        /// The body for anti spam.
        /// </param>
        void Send(MailMessage mailMessage, string bodyForAntiSpam = null);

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
        void Send(
            SmtpClient client, 
            string from, 
            string to, 
            string subject, 
            string body, 
            string bodyForAntiSpam = null, 
            params Attachment[] attachments);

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
        void Send(
            string from, 
            string to, 
            string subject, 
            string body, 
            string bodyForAntiSpam = null, 
            params Attachment[] attachments);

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
        void Send(
            SmtpClient client, 
            string fromMailAddress, 
            IList<string> addresses, 
            string subject, 
            string body, 
            string bodyForAntiSpam = null, 
            params Attachment[] attachments);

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
        void Send(
            string fromMailAddress, 
            IList<string> addresses, 
            string subject, 
            string body, 
            string bodyForAntiSpam = null, 
            params Attachment[] attachments);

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
        void Send(
            SmtpClient client, 
            string fromMailAddress, 
            IList<string> addresses, 
            IList<string> ccAddresses, 
            string subject, 
            string body, 
            string bodyForAntiSpam = null, 
            params Attachment[] attachments);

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
        void Send(
            string fromMailAddress, 
            IList<string> addresses, 
            IList<string> ccAddresses, 
            string subject, 
            string body, 
            string bodyForAntiSpam = null, 
            params Attachment[] attachments);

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
        void SendSeparately(
            SmtpClient client, 
            string fromMailAddress, 
            IList<string> addresses, 
            string subject, 
            string body, 
            string bodyForAntiSpam = null, 
            params Attachment[] attachments);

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
        void SendSeparately(
            string fromMailAddress, 
            IList<string> addresses, 
            string subject, 
            string body, 
            string bodyForAntiSpam = null, 
            params Attachment[] attachments);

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
        void Send(
            string fromMailAddress, 
            IList<string> addresses, 
            string subject, 
            string body, 
            IList<string> attachments, 
            string bodyForAntiSpam = null);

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
        void Send(
            string from, 
            string to, 
            string subject, 
            string body, 
            IList<string> attachments, 
            string bodyForAntiSpam = null);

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
        void Send(
            string fromMailAddress, 
            IList<string> addresses, 
            IList<string> ccAddresses, 
            string subject, 
            string body, 
            IList<string> attachments, 
            string bodyForAntiSpam = null);
    }
}