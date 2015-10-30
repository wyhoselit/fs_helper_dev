// --------------------------------------------------------------------------------------------------------------------
// <copyright file="XmppAccesser.cs" company="">
//   
// </copyright>
// <summary>
//   The xmpp accesser.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.Communication.Xmpp
{
    #region

    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Reflection;
    using System.Security.Authentication;

    using Foreshow.Helper.Model;

    using log4net;

    using Sharp.Xmpp;
    using Sharp.Xmpp.Client;
    using Sharp.Xmpp.Im;

    #endregion

    /// <summary>
    /// The xmpp accesser.
    /// </summary>
    public class XmppAccesser : IDisposable
    {
        /// <summary>
        /// The logger.
        /// </summary>
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// The _xmpp client.
        /// </summary>
        private XmppClient _xmppClient;

        /// <summary>
        /// Initializes a new instance of the <see cref="XmppAccesser"/> class.
        /// </summary>
        /// <param name="username">
        /// The username.
        /// </param>
        /// <param name="password">
        /// The password.
        /// </param>
        public XmppAccesser(string username, string password)
        {
            SetXmppSetting(new XmppSetting(username, password));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="XmppAccesser"/> class.
        /// </summary>
        /// <param name="hostname">
        /// The hostname.
        /// </param>
        /// <param name="username">
        /// The username.
        /// </param>
        /// <param name="password">
        /// The password.
        /// </param>
        public XmppAccesser(string hostname, string username, string password)
        {
            SetXmppSetting(new XmppSetting(hostname, username, password));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="XmppAccesser"/> class.
        /// </summary>
        /// <param name="hostname">
        /// The hostname.
        /// </param>
        /// <param name="port">
        /// The port.
        /// </param>
        /// <param name="username">
        /// The username.
        /// </param>
        /// <param name="password">
        /// The password.
        /// </param>
        public XmppAccesser(string hostname, int port, string username, string password)
        {
            SetXmppSetting(new XmppSetting(hostname, username, password) { Port = port });
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="XmppAccesser"/> class.
        /// </summary>
        /// <param name="hostname">
        /// The hostname.
        /// </param>
        /// <param name="port">
        /// The port.
        /// </param>
        /// <param name="username">
        /// The username.
        /// </param>
        /// <param name="password">
        /// The password.
        /// </param>
        /// <param name="tls">
        /// The tls.
        /// </param>
        public XmppAccesser(string hostname, int port, string username, string password, bool tls)
        {
            SetXmppSetting(new XmppSetting(hostname, username, password) { Port = port, Tls = tls });
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="XmppAccesser"/> class.
        /// </summary>
        /// <param name="xmppSetting">
        /// The xmpp setting.
        /// </param>
        public XmppAccesser(IXmppSetting xmppSetting)
        {
            SetXmppSetting(xmppSetting);
        }

        /// <summary>
        /// Gets the contacts.
        /// </summary>
        public List<Contact> Contacts
        {
            get
            {
                if (Connected.Status)
                {
                    return _xmppClient.GetRoster().ToContacts();
                }

                return new List<Contact>();
            }
        }

        /// <summary>
        /// Gets the connected.
        /// </summary>
        public OperationStatus Connected
        {
            get
            {
                var optStatus = new OperationStatus { Status = true };

                if (_xmppClient.Connected)
                {
                    optStatus.Message = "Connected as " + _xmppClient.Jid;
                    return optStatus;
                }

                Logger.Info("xmpp Client not connected. Try Connect Aagin");
                return Connect();
            }
        }

        /// <summary>
        /// Gets the get server info.
        /// </summary>
        public string GetServerInfo
        {
            get
            {
                return "Server/Port: " + _xmppClient.Hostname + "/" + _xmppClient.Port + Environment.NewLine
                       + "Username: " + _xmppClient.Username + Environment.NewLine + "Password: "
                       + _xmppClient.Password.Left(3) + Environment.NewLine;
            }
        }

        /// <summary>
        /// Gets the sender.
        /// </summary>
        public string Sender
        {
            get
            {
                return Connected.Status ? _xmppClient.Jid.ToString() : Connected.Message;
            }
        }

        /// <summary>
        /// The dispose.
        /// </summary>
        public void Dispose()
        {
            if (_xmppClient.Connected)
            {
                _xmppClient.Close();
            }
        }

        /// <summary>
        /// The get jid.
        /// </summary>
        /// <param name="searchId">
        /// The search id.
        /// </param>
        /// <returns>
        /// The <see cref="Contact"/>.
        /// </returns>
        public Contact GetJid(string searchId)
        {
            searchId = searchId.Trim();
            var thisJid =
                _xmppClient.GetRoster()
                    .Where(
                        w =>
                        w.Name.Equals(searchId, StringComparison.InvariantCultureIgnoreCase)
                        || w.Jid.ToString().Equals(searchId, StringComparison.InvariantCultureIgnoreCase))
                    .Select(s => s.Jid)
                    .FirstOrDefault() ?? new Jid(searchId);

            return thisJid.ToContact(searchId);
        }

        /// <summary>
        /// The set xmpp setting.
        /// </summary>
        /// <param name="xmppSetting">
        /// The xmpp setting.
        /// </param>
        /// <returns>
        /// The <see cref="OperationStatus"/>.
        /// </returns>
        private OperationStatus SetXmppSetting(IXmppSetting xmppSetting)
        {
            _xmppClient = xmppSetting.XmppClient;
            return Connect();
        }

        /// <summary>
        /// The send message.
        /// </summary>
        /// <param name="recipients">
        /// The recipients.
        /// </param>
        /// <param name="message">
        /// The message.
        /// </param>
        /// <returns>
        /// The <see cref="OperationStatus"/>.
        /// </returns>
        public OperationStatus SendMessage(string recipients, string message)
        {
            return SendMessage(recipients, message, ',');
        }

        /// <summary>
        /// The send message.
        /// </summary>
        /// <param name="recipients">
        /// The recipients.
        /// </param>
        /// <param name="message">
        /// The message.
        /// </param>
        /// <param name="split">
        /// The split.
        /// </param>
        /// <returns>
        /// The <see cref="OperationStatus"/>.
        /// </returns>
        public OperationStatus SendMessage(string recipients, string message, char split = ',')
        {
            return SendMessage(recipients.Split(split).ToList(), message);
        }

        /// <summary>
        /// The connect.
        /// </summary>
        /// <returns>
        /// The <see cref="OperationStatus"/>.
        /// </returns>
        public OperationStatus Connect()
        {
            var optStatus = new OperationStatus { Status = true };
            if (_xmppClient.IsNull())
            {
                optStatus.Message = "No setting.";
                optStatus.Status = false;
                return optStatus;
            }

            optStatus.Status = _xmppClient.Connected;

            if (_xmppClient.Connected)
            {
                return optStatus;
            }

            try
            {
                _xmppClient.Connect();
                optStatus.Message = "Connected as " + _xmppClient.Jid;
                optStatus.Status = _xmppClient.Connected;

                return optStatus;
            }
            catch (AuthenticationException exp)
            {
                Logger.Info(GetServerInfo);

                Logger.Error(exp.Message.TraceMethod(), exp);
                return OperationStatus.CreateFromException(exp.Message, exp);
            }
            catch (IOException exp)
            {
                Logger.Warn("Xmpp Server Connect Error");
                Logger.Info(GetServerInfo);
                Logger.Error(exp.Message.TraceMethod(), exp);
                return OperationStatus.CreateFromException("Connect xmpp server error.\n " + exp.Message, exp);
            }
            catch (ObjectDisposedException exp)
            {
                Logger.Warn("Xmpp Server Connect Error");
                Logger.Info(GetServerInfo);

                Logger.Error(exp.Message.TraceMethod(), exp);
                return OperationStatus.CreateFromException("Connect xmpp server error.\n " + exp.Message, exp);
            }
            catch (XmppException exp)
            {
                Logger.Warn("Xmpp Server Connect Error");
                Logger.Info(GetServerInfo);

                Logger.Error(exp.Message.TraceMethod(), exp);
                return OperationStatus.CreateFromException("Connect xmpp server error.\n " + exp.Message, exp);
            }
            catch (Exception exp)
            {
                Logger.Warn("Xmpp Server Connect Error");
                Logger.Info(GetServerInfo);
                return OperationStatus.CreateFromException("Connect xmpp server error.\n " + GetServerInfo, exp);
            }
        }

        /// <summary>
        /// The send message.
        /// </summary>
        /// <param name="recipients">
        /// The recipients.
        /// </param>
        /// <param name="message">
        /// The message.
        /// </param>
        /// <returns>
        /// The <see cref="OperationStatus"/>.
        /// </returns>
        public OperationStatus SendMessage(List<string> recipients, string message)
        {
            try
            {
                var optStatus = Connected;
                message = message.RegReplace("\n", Environment.NewLine).RegReplace(@"\\n", Environment.NewLine);
                Logger.Info("SendMessage: " + optStatus.Message);
                optStatus.Message = "Message: " + message;
                optStatus.Message = "Send to: ";
                foreach (var to in recipients.Select(GetJid))
                {
                    optStatus.Message = to.ToString();
                    _xmppClient.SendMessage(to.GetJid, message, type: MessageType.Chat); // ,
                }

                return optStatus;
            }
            catch (XmppException exp)
            {
                Logger.Info(GetServerInfo);

                Logger.Error(exp.Message.TraceMethod(), exp);
                return OperationStatus.CreateFromException(exp.Message, exp);
            }
            catch (Exception exp)
            {
                Logger.Info(GetServerInfo);
                Logger.Error(exp.Message.TraceMethod(), exp);
                return OperationStatus.CreateFromException(exp.Message, exp);
            }
        }
    }
}