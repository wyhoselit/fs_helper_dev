// --------------------------------------------------------------------------------------------------------------------
// <copyright file="XmppSetting.cs" company="">
//   
// </copyright>
// <summary>
//   The xmpp setting.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.Communication.Xmpp
{
    #region

    using System;
    using System.Net.Mail;
    using System.Reflection;

    using log4net;

    using Sharp.Xmpp.Client;

    #endregion

    /// <summary>
    /// The xmpp setting.
    /// </summary>
    public class XmppSetting : IXmppSetting
    {
        /// <summary>
        /// The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// Initializes a new instance of the <see cref="XmppSetting"/> class.
        /// </summary>
        /// <param name="hostname">
        /// The hostname.
        /// </param>
        /// <param name="senderMail">
        /// The sender mail.
        /// </param>
        /// <param name="senderPassword">
        /// The sender password.
        /// </param>
        public XmppSetting(string hostname, string senderMail, string senderPassword)
        {
            Hostname = hostname;
            SenderMail = senderMail;
            SenderPassword = senderPassword;
            Port = 5222;
            Tls = true;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="XmppSetting"/> class.
        /// </summary>
        /// <param name="senderMail">
        /// The sender mail.
        /// </param>
        /// <param name="senderPassword">
        /// The sender password.
        /// </param>
        public XmppSetting(string senderMail, string senderPassword)
        {
            SenderMail = senderMail;
            SenderPassword = senderPassword;
            Port = 5222;
            Tls = true;
        }

        /// <summary>
        /// Gets the xmpp client.
        /// </summary>
        public XmppClient XmppClient
        {
            get
            {
                try
                {
                    if (Hostname.IsEmpty())
                    {
                        var sender = new MailAddress(SenderMail);
                        Hostname = sender.Host;
                    }

                    return new XmppClient(Hostname, SenderMail, SenderPassword, Port, Tls);
                }
                catch (Exception exp)
                {
                    Logger.Error("XmppClient Create Error.", exp);
                    Logger.Info("Sender: {0}, Port: {1}, Tls: {2}".FormatString(SenderMail, Port, Tls));
                    return null;
                }
            }
        }

        /// <summary>
        /// Gets the sender mail.
        /// </summary>
        public string SenderMail { get; private set; }

        /// <summary>
        /// Gets the sender password.
        /// </summary>
        public string SenderPassword { get; private set; }

        /// <summary>
        /// Gets or sets the port.
        /// </summary>
        public int Port { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether tls.
        /// </summary>
        public bool Tls { get; set; }

        /// <summary>
        /// Gets the hostname.
        /// </summary>
        public string Hostname { get; private set; }
    }
}