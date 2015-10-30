// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IMailSenderSettings.cs" company="">
//   
// </copyright>
// <summary>
//   Mail Server Setting Represent
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.Communication.Mail
{
    /// <summary>
    ///     Mail Server Setting Represent
    /// </summary>
    public interface IMailSenderSettings
    {
        /// <summary>
        ///     SMTP server.
        /// </summary>
        /// <value>
        ///     The SMTP server.
        /// </value>
        string SmtpServer { get; }

        /// <summary>
        ///     SMPT server port.
        /// </summary>
        /// <value>
        ///     The SMPT server port.
        /// </value>
        int SmtpServerPort { get; }

        /// <summary>
        ///     SMTP user.
        /// </summary>
        /// <value>
        ///     TSMTP user.
        /// </value>
        string SmtpUserName { get; }

        /// <summary>
        ///     SMTP password.
        /// </summary>
        /// <value>
        ///     SMTP password.
        /// </value>
        string SmtpPassword { get; }

        /// <summary>
        ///     Anti-spam pool message life time in min.
        /// </summary>
        /// <value>
        ///     The anti spam pool message life time.
        /// </value>
        int AntiSpamPoolMessageLifeTime { get; }

        /// <summary>
        ///     Gets a value indicating whether [aniti spam messages pool on].
        /// </summary>
        /// <value>
        ///     <c>true</c> if [aniti spam messages pool on]; otherwise, <c>false</c>.
        /// </value>
        bool AntiSpamMessagesPoolOn { get; }

        /// <summary>
        ///     Gets a value indicating whether [enable SSL].
        /// </summary>
        /// <value>
        ///     <c>true</c> if [enable SSL]; otherwise, <c>false</c>.
        /// </value>
        bool EnableSsl { get; }
    }
}