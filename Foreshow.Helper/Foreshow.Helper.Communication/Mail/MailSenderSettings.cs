#region

using System.Collections.Specialized;
using System.Configuration;
using Foreshow.Helper.Communication.Model;

#endregion

namespace Foreshow.Helper.Communication.Mail
{
    /// <summary>
    ///     MailSender smtp setting Represents
    /// </summary>
    public sealed class MailSenderSettings : IMailSenderSettings
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="MailSenderSettings" /> class.
        /// </summary>
        /// <param name="smtpServer">The SMTP server.</param>
        /// <param name="smtpServerPort">The SMTP server port.</param>
        /// <param name="smtpUserName">Name of the SMTP user.</param>
        /// <param name="smtPassword">The SMT password.</param>
        /// <param name="enableSsl">if set to <c>true</c> [enable SSL].</param>
        /// <param name="antiSpamMessagesPoolOn">if set to <c>true</c> [anti spam messages pool on].</param>
        /// <param name="antiSpamPoolMessageLifeTime">The anti spam pool message life time.</param>
        public MailSenderSettings(
            string smtpServer, int smtpServerPort
            , string smtpUserName, string smtPassword
            , bool enableSsl = false
            , bool antiSpamMessagesPoolOn = false, int antiSpamPoolMessageLifeTime = 5)
        {
            SmtpServer = smtpServer;
            SmtpServerPort = smtpServerPort;
            SmtpUserName = smtpUserName;
            SmtpPassword = smtPassword;
            EnableSsl = enableSsl;
            AntiSpamMessagesPoolOn = antiSpamMessagesPoolOn;
            AntiSpamPoolMessageLifeTime = antiSpamPoolMessageLifeTime;
        }

        /// <summary>
        ///     Initializes a new instance of the <see cref="MailSenderSettings" /> class.
        /// </summary>
        /// <param name="confSectionName">Name of the conf section.</param>
        /// <exception cref="Foreshow.Helper.Communication.Model.MailSenderException">
        ///     No MailSenderSettings ' + confSectionName + '
        ///     section in config file.
        /// </exception>
        public MailSenderSettings(string confSectionName = "MailSenderSettings")
        {
            SmtpServerPort = 25;
            AntiSpamPoolMessageLifeTime = 5;
            AntiSpamMessagesPoolOn = false;
            var confSection = (NameValueCollection) ConfigurationManager.GetSection(confSectionName);
            if (confSection.IsNull())
            {
                throw new MailSenderException("No MailSenderSettings '" + confSectionName + "' section in config file.");
            }
            LoadGeneralSetting(confSection);
            LoadExtraSetting(confSection);
        }

        /// <summary>
        ///     SMTP server.
        /// </summary>
        /// <value>
        ///     The SMTP server.
        /// </value>
        public string SmtpServer { get; private set; }

        public int SmtpServerPort { get; private set; }

        public string SmtpUserName { get; private set; }

        public string SmtpPassword { get; private set; }

        public int AntiSpamPoolMessageLifeTime { get; private set; }

        public bool AntiSpamMessagesPoolOn { get; private set; }

        public bool EnableSsl { get; private set; }

        private void LoadExtraSetting(NameValueCollection config)
        {
            SmtpServer = config["SmtpServer"];
            if (SmtpServer.IsEmpty())
                throw new MailSenderException(
                    "MailSenderSettings SmtpServerAddress is empty or missing from config file.");
            var smtpServerPortString = config["SmtpServerPort"];
            if (!smtpServerPortString.IsEmpty())
            {
                SmtpServerPort = int.Parse(smtpServerPortString);
            }
            SmtpUserName = config["SmtpUserName"];
            SmtpPassword = config["SmtpPassword"];
        }

        private void LoadGeneralSetting(NameValueCollection config)
        {
            var antiSpamPoolMessageLifeTimeString = config["AntiSpamPoolMessageLifeTime"];
            if (!antiSpamPoolMessageLifeTimeString.IsEmpty())
            {
                AntiSpamPoolMessageLifeTime = int.Parse(antiSpamPoolMessageLifeTimeString);
            }
            var antiSpamMessagesPoolOnString = config["AntiSpamMessagesPoolOn"];
            if (!antiSpamPoolMessageLifeTimeString.IsEmpty())
            {
                AntiSpamMessagesPoolOn = bool.Parse(antiSpamMessagesPoolOnString);
            }
            var enableSslString = config["EnableSsl"];
            if (!enableSslString.IsEmpty())
            {
                EnableSsl = bool.Parse(enableSslString);
            }
        }
    }
}