// --------------------------------------------------------------------------------------------------------------------
// <copyright file="MailSenderAsyncExtensions.cs" company="">
//   
// </copyright>
// <summary>
//   The mail sender async extensions.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.Communication.Mail
{
    #region

    using System.Collections.Generic;
    using System.Net.Mail;
    using System.Threading.Tasks;

    #endregion

    /// <summary>
    /// The mail sender async extensions.
    /// </summary>
    public static class MailSenderAsyncExtensions
    {
        /// <summary>
        /// Sends the asynchronous.
        /// </summary>
        /// <param name="mailSender">
        /// The mail sender.
        /// </param>
        /// <param name="client">
        /// The client.
        /// </param>
        /// <param name="from">
        /// From.
        /// </param>
        /// <param name="to">
        /// To.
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
        /// <returns>
        /// The <see cref="Task"/>.
        /// </returns>
        public static Task SendAsync(
            this IMailSender mailSender, 
            SmtpClient client, 
            string from, 
            string to, 
            string subject, 
            string body, 
            string bodyForAntiSpam = null, 
            params Attachment[] attachments)
        {
            return Task.Run(() => mailSender.Send(client, from, to, subject, body, bodyForAntiSpam, attachments));
        }

        /// <summary>
        /// Sends the asynchronous.
        /// </summary>
        /// <param name="mailSender">
        /// The mail sender.
        /// </param>
        /// <param name="from">
        /// From.
        /// </param>
        /// <param name="to">
        /// To.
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
        /// <returns>
        /// The <see cref="Task"/>.
        /// </returns>
        public static Task SendAsync(
            this IMailSender mailSender, 
            string from, 
            string to, 
            string subject, 
            string body, 
            string bodyForAntiSpam = null, 
            params Attachment[] attachments)
        {
            return
                Task.Run(
                    () => mailSender.Send(mailSender.SmtpClient, from, to, subject, body, bodyForAntiSpam, attachments));
        }

        /// <summary>
        /// The send async.
        /// </summary>
        /// <param name="mailSender">
        /// The mail sender.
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
        /// <param name="attachments">
        /// The attachments.
        /// </param>
        /// <param name="bodyForAntiSpam">
        /// The body for anti spam.
        /// </param>
        /// <returns>
        /// The <see cref="Task"/>.
        /// </returns>
        public static Task SendAsync(
            this IMailSender mailSender, 
            string from, 
            string to, 
            string subject, 
            string body, 
            IList<string> attachments, 
            string bodyForAntiSpam = null)
        {
            attachments = attachments.IsNull() ? new List<string>() : attachments;
            return SendAsync(mailSender, from, to, subject, body, bodyForAntiSpam, attachments.ToAttachments());
        }

        /// <summary>
        /// Sends the separately asynchronous.
        /// </summary>
        /// <param name="mailSender">
        /// The mail sender.
        /// </param>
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
        /// <param name="bodyForAniSpam">
        /// The body for ani spam.
        /// </param>
        /// <param name="attachments">
        /// The attachments.
        /// </param>
        /// <returns>
        /// The <see cref="Task"/>.
        /// </returns>
        public static Task SendSeparatelyAsync(
            this IMailSender mailSender, 
            SmtpClient client, 
            string fromMailAddress, 
            IList<string> addresses, 
            string subject, 
            string body, 
            string bodyForAniSpam = null, 
            params Attachment[] attachments)
        {
            return
                Task.Run(
                    () =>
                    mailSender.SendSeparately(
                        client, 
                        fromMailAddress, 
                        addresses, 
                        subject, 
                        body, 
                        bodyForAniSpam, 
                        attachments));
        }

        /// <summary>
        /// The send async.
        /// </summary>
        /// <param name="mailSender">
        /// The mail sender.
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
        /// <param name="attachments">
        /// The attachments.
        /// </param>
        /// <param name="bodyForAntiSpam">
        /// The body for anti spam.
        /// </param>
        /// <returns>
        /// The <see cref="Task"/>.
        /// </returns>
        public static Task SendAsync(
            this IMailSender mailSender, 
            string fromMailAddress, 
            IList<string> addresses, 
            string subject, 
            string body, 
            IList<string> attachments, 
            string bodyForAntiSpam = null)
        {
            attachments = attachments.IsNull() ? new List<string>() : attachments;
            return SendAsync(
                mailSender, 
                fromMailAddress, 
                addresses, 
                subject, 
                body, 
                bodyForAntiSpam, 
                attachments.ToAttachments());
        }

        /// <summary>
        /// Sends the separately asynchronous.
        /// </summary>
        /// <param name="mailSender">
        /// The mail sender.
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
        /// <param name="bodyForAniSpam">
        /// The body for ani spam.
        /// </param>
        /// <param name="attachments">
        /// The attachments.
        /// </param>
        /// <returns>
        /// The <see cref="Task"/>.
        /// </returns>
        public static Task SendSeparatelyAsync(
            this IMailSender mailSender, 
            string fromMailAddress, 
            IList<string> addresses, 
            string subject, 
            string body, 
            string bodyForAniSpam = null, 
            params Attachment[] attachments)
        {
            return SendSeparatelyAsync(
                mailSender, 
                mailSender.SmtpClient, 
                fromMailAddress, 
                addresses, 
                subject, 
                body, 
                bodyForAniSpam, 
                attachments);
        }

        /// <summary>
        /// Sends the asynchronous.
        /// </summary>
        /// <param name="mailSender">
        /// The mail sender.
        /// </param>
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
        /// <returns>
        /// The <see cref="Task"/>.
        /// </returns>
        public static Task SendAsync(
            this IMailSender mailSender, 
            SmtpClient client, 
            string fromMailAddress, 
            IList<string> addresses, 
            string subject, 
            string body, 
            string bodyForAntiSpam = null, 
            params Attachment[] attachments)
        {
            return
                Task.Run(
                    () =>
                    mailSender.Send(client, fromMailAddress, addresses, subject, body, bodyForAntiSpam, attachments));
        }

        /// <summary>
        /// Sends the asynchronous.
        /// </summary>
        /// <param name="mailSender">
        /// The mail sender.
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
        /// <returns>
        /// The <see cref="Task"/>.
        /// </returns>
        public static Task SendAsync(
            this IMailSender mailSender, 
            string fromMailAddress, 
            IList<string> addresses, 
            string subject, 
            string body, 
            string bodyForAntiSpam = null, 
            params Attachment[] attachments)
        {
            return SendAsync(
                mailSender, 
                mailSender.SmtpClient, 
                fromMailAddress, 
                addresses, 
                subject, 
                body, 
                bodyForAntiSpam, 
                attachments);
        }

        /// <summary>
        /// Sends the asynchronous.
        /// </summary>
        /// <param name="mailSender">
        /// The mail sender.
        /// </param>
        /// <param name="fromMailAddress">
        /// From mail address.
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
        /// <returns>
        /// The <see cref="Task"/>.
        /// </returns>
        public static Task SendAsync(
            this IMailSender mailSender, 
            string fromMailAddress, 
            IList<string> addresses, 
            IList<string> ccAddresses, 
            string subject, 
            string body, 
            string bodyForAntiSpam = null, 
            params Attachment[] attachments)
        {
            return
                Task.Run(
                    () =>
                    mailSender.Send(
                        mailSender.SmtpClient, 
                        fromMailAddress, 
                        addresses, 
                        ccAddresses, 
                        subject, 
                        body, 
                        bodyForAntiSpam, 
                        attachments));
        }

        /// <summary>
        /// The send aync.
        /// </summary>
        /// <param name="mailSender">
        /// The mail sender.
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
        /// <param name="attachments">
        /// The attachments.
        /// </param>
        /// <param name="bodyForAntiSpam">
        /// The body for anti spam.
        /// </param>
        /// <returns>
        /// The <see cref="Task"/>.
        /// </returns>
        public static Task SendAync(
            this IMailSender mailSender, 
            string fromMailAddress, 
            IList<string> addresses, 
            IList<string> ccAddresses, 
            string subject, 
            string body, 
            IList<string> attachments, 
            string bodyForAntiSpam = null)
        {
            attachments = attachments.IsNull() ? new List<string>() : attachments;
            return SendAsync(
                mailSender, 
                fromMailAddress, 
                addresses, 
                ccAddresses, 
                subject, 
                body, 
                bodyForAntiSpam, 
                attachments.ToAttachments());
        }

        /// <summary>
        /// Sends the specified mail sender.
        /// </summary>
        /// <param name="mailSender">
        /// The mail sender.
        /// </param>
        /// <param name="fromMailAddress">
        /// From mail address.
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
        /// <returns>
        /// The <see cref="Task"/>.
        /// </returns>
        public static Task Send(
            this IMailSender mailSender, 
            string fromMailAddress, 
            IList<string> addresses, 
            IList<string> ccAddresses, 
            string subject, 
            string body, 
            string bodyForAntiSpam = null, 
            params Attachment[] attachments)
        {
            return SendAsync(
                mailSender, 
                fromMailAddress, 
                addresses, 
                ccAddresses, 
                subject, 
                body, 
                bodyForAntiSpam, 
                attachments);
        }

        /// <summary>
        /// The send separately async.
        /// </summary>
        /// <param name="mailSender">
        /// The mail sender.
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
        /// <param name="attachments">
        /// The attachments.
        /// </param>
        /// <param name="bodyForAntiSpam">
        /// The body for anti spam.
        /// </param>
        /// <returns>
        /// The <see cref="Task"/>.
        /// </returns>
        public static Task SendSeparatelyAsync(
            this IMailSender mailSender, 
            string fromMailAddress, 
            IList<string> addresses, 
            string subject, 
            string body, 
            IList<string> attachments, 
            string bodyForAntiSpam = null)
        {
            attachments = attachments.IsNull() ? new List<string>() : attachments;
            return SendSeparatelyAsync(
                mailSender, 
                fromMailAddress, 
                addresses, 
                subject, 
                body, 
                bodyForAntiSpam, 
                attachments.ToAttachments());
        }
    }
}