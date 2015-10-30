// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IXmppSetting.cs" company="">
//   
// </copyright>
// <summary>
//   The XmppSetting interface.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.Communication.Xmpp
{
    #region

    using Sharp.Xmpp.Client;

    #endregion

    /// <summary>
    /// The XmppSetting interface.
    /// </summary>
    public interface IXmppSetting
    {
        /// <summary>
        /// Gets the hostname.
        /// </summary>
        string Hostname { get; }

        /// <summary>
        /// Gets the sender mail.
        /// </summary>
        string SenderMail { get; }

        /// <summary>
        /// Gets the sender password.
        /// </summary>
        string SenderPassword { get; }

        /// <summary>
        /// Gets the port.
        /// </summary>
        int Port { get; }

        /// <summary>
        /// Gets a value indicating whether tls.
        /// </summary>
        bool Tls { get; }

        /// <summary>
        /// Gets the xmpp client.
        /// </summary>
        XmppClient XmppClient { get; }
    }
}