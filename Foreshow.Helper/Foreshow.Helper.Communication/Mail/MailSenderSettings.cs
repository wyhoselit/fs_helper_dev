// --------------------------------------------------------------------------------------------------------------------
// <copyright file="MailSenderSettings.cs" company="">
//   
// </copyright>
// <summary>
//   MailSender smtp setting Represents
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.Communication.Mail
{
    #region

    using System.Collections.Specialized;
    using System.Configuration;
    using System.Reflection;

    using Foreshow.Helper.Communication.Model;

    using log4net;

    #endregion

    /// <summary>
    ///     MailSender smtp setting Represents
    /// </summary>
    public sealed class MailSenderSettings : IMailSenderSettings
    {
        /// <summary>
        /// The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// Initializes a new instance of the <see cref="MailSenderSettings"/> class.
        /// </summary>
        /// <param name="smtpServer">
        /// The SMTP server.
        /// </param>
        /// <param name="smtpServerPort">
        /// The SMTP server port.
        /// </param>
        /// <param name="smtpUserName">
        /// Name of the SMTP user.
        /// </param>
        /// <param name="smtpPassword">
        /// The SMTP password.
        /// </param>
        /// <param name="enableSsl">
        /// if set to <c>true</c> [enable SSL].
        /// </param>
        /// <param name="antiSpamMessagesPoolOn">
        /// if set to <c>true</c> [anti spam messages pool on].
        /// </param>
        /// <param name="antiSpamPoolMessageLifeTime">
        /// The anti spam pool message life time.
        /// </param>
        public MailSenderSettings(
            string smtpServer, 
            int smtpServerPort, 
            string smtpUserName, 
            string smtpPassword, 
            bool enableSsl = false, 
            bool antiSpamMessagesPoolOn = false, 
            int antiSpamPoolMessageLifeTime = 5)
        {
            Logger.Info("MailSenderSettings: from smtpServer:port");

            SmtpServer = smtpServer;
            SmtpServerPort = smtpServerPort;
            SmtpUserName = smtpUserName;
            SmtpPassword = smtpPassword;
            EnableSsl = enableSsl;
            AntiSpamMessagesPoolOn = antiSpamMessagesPoolOn;
            AntiSpamPoolMessageLifeTime = antiSpamPoolMessageLifeTime;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MailSenderSettings"/> class.
        /// </summary>
        /// <param name="confSectionName">
        /// Name of the conf section.
        /// </param>
        /// <exception cref="Foreshow.Helper.Communication.Model.MailSenderException">
        /// No MailSenderSettings ' + confSectionName + '
        ///     section in config file.
        /// </exception>
        public MailSenderSettings(string confSectionName = "MailSenderSettings")
        {
            Logger.Info("MailSenderSettings: get Setting From " + confSectionName);

            SmtpServerPort = 25;
            AntiSpamPoolMessageLifeTime = 5;
            AntiSpamMessagesPoolOn = false;
            var confSection = (NameValueCollection)ConfigurationManager.GetSection(confSectionName);
            if (confSection.IsNull())
            {
                Logger.Error("No MailSenderSettings '" + confSectionName + "' section in config file.");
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

        /// <summary>
        /// Gets the smtp server port.
        /// </summary>
        public int SmtpServerPort { get; private set; }

        /// <summary>
        /// Gets the smtp user name.
        /// </summary>
        public string SmtpUserName { get; private set; }

        /// <summary>
        /// Gets the smtp password.
        /// </summary>
        public string SmtpPassword { get; private set; }

        /// <summary>
        /// Gets the anti spam pool message life time.
        /// </summary>
        public int AntiSpamPoolMessageLifeTime { get; private set; }

        /// <summary>
        /// Gets a value indicating whether anti spam messages pool on.
        /// </summary>
        public bool AntiSpamMessagesPoolOn { get; private set; }

        /// <summary>
        /// Gets a value indicating whether enable ssl.
        /// </summary>
        public bool EnableSsl { get; private set; }

        /// <summary>
        /// The load extra setting.
        /// </summary>
        /// <param name="config">
        /// The config.
        /// </param>
        private void LoadExtraSetting(NameValueCollection config)
        {
            Logger.Info("LoadExtraSetting: AntiSpamPoolMessageLifeTime,AntiSpamMessagesPoolOn,EnableSsl");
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

        /// <summary>
        /// The load general setting.
        /// </summary>
        /// <param name="config">
        /// The config.
        /// </param>
        /// <exception cref="MailSenderException">
        /// </exception>
        private void LoadGeneralSetting(NameValueCollection config)
        {
            Logger.Info("LoadGeneralSetting: ");

            Logger.Info("LoadGeneralSetting: SmtpServer, SmtpServerPort,SmtpUserName,SmtpPassword");
            SmtpServer = config["SmtpServer"];
            if (SmtpServer.IsEmpty())
            {
                Logger.Error(
                    "LoadGeneralSetting: MailSenderSettings SmtpServerAddress is empty or missing from config file.");
                throw new MailSenderException(
                    "MailSenderSettings SmtpServerAddress is empty or missing from config file.");
            }

            var smtpServerPortString = config["SmtpServerPort"];
            if (!smtpServerPortString.IsEmpty())
            {
                SmtpServerPort = int.Parse(smtpServerPortString);
            }

            SmtpUserName = config["SmtpUserName"];
            SmtpPassword = config["SmtpPassword"];
        }
    }
}