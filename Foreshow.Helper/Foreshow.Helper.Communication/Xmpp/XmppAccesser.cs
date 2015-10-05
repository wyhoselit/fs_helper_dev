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

namespace Foreshow.Helper.Communication.Xmpp
{
    public class XmppAccesser : IDisposable
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private XmppClient _xmppClient;

        public XmppAccesser(string username, string password)
        {
            SetXmppSetting(new XmppSetting(username, password));
        }

        public XmppAccesser(string hostname, string username, string password)
        {
            SetXmppSetting(new XmppSetting(hostname, username, password));
        }

        public XmppAccesser(string hostname, int port, string username, string password)
        {
            SetXmppSetting(new XmppSetting(hostname, username, password)
            {
                Port = port
            });
        }

        public XmppAccesser(string hostname, int port, string username, string password, bool tls)
        {
            SetXmppSetting(new XmppSetting(hostname, username, password)
            {
                Port = port,
                Tls = tls
            });
        }

        public XmppAccesser(IXmppSetting xmppSetting)
        {
            SetXmppSetting(xmppSetting);
        }

        public List<Contact> Contacts
        {
            get
            {
                if (Connected.Status)
                    return _xmppClient
                        .GetRoster()
                        .ToContacts();
                return new List<Contact>();
            }
        }

        public Contact GetJid(string searchId)
        {
            searchId = searchId.Trim();
            var thisJid =
                _xmppClient.GetRoster()
                    .Where(w => w.Name.Equals(searchId,StringComparison.InvariantCultureIgnoreCase)
                        || w.Jid.ToString().Equals(searchId,StringComparison.InvariantCultureIgnoreCase))
                    .Select(s => s.Jid)
                    .FirstOrDefault()
                    ?? new Jid(searchId)
                    ;

            return thisJid.ToContact(searchId);
        }

        public OperationStatus Connected
        {
            get
            {
                var optStatus = new OperationStatus {Status = true};

                if (_xmppClient.Connected)
                {
                    optStatus.Message = "Connected as " + _xmppClient.Jid;
                    return optStatus;
                }
                Logger.Info("xmpp Client not connected. Try Connect Aagin");
                return Connect();
            }
        }

        public string GetServerInfo
        {
            get
            {
                return "Server/Port: " + _xmppClient.Hostname + "/" + _xmppClient.Port + Environment.NewLine +
                       "Username: " + _xmppClient.Username + Environment.NewLine +
                       "Password: " + _xmppClient.Password.Left(3)+ Environment.NewLine ;
            }
        }

        public string Sender
        {
            get
            {
                return Connected.Status
                    ? _xmppClient.Jid.ToString()
                    : Connected.Message;
            }
        }

        public void Dispose()
        {
            if (_xmppClient.Connected)
                _xmppClient.Close();
        }

        private OperationStatus SetXmppSetting(IXmppSetting xmppSetting)
        {
            _xmppClient = xmppSetting.XmppClient;
            return Connect();
        }

        public OperationStatus SendMessage(string recipients, string message)
        {
            return SendMessage(recipients, message, ',');
        }

        public OperationStatus SendMessage(string recipients, string message, char split = ',')
        {
            return SendMessage(recipients.Split(split).ToList(), message);
        }

        public OperationStatus Connect()
        {
            var optStatus = new OperationStatus {Status = true};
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
                return OperationStatus.CreateFromException("Connect xmpp server error.\n " +
                                                           exp.Message, exp);
            }
            catch (ObjectDisposedException exp)
            {
                Logger.Warn("Xmpp Server Connect Error");
                Logger.Info(GetServerInfo);

                Logger.Error(exp.Message.TraceMethod(), exp);
                return OperationStatus.CreateFromException("Connect xmpp server error.\n " +
                                                           exp.Message, exp);
            }
            catch (XmppException exp)
            {
                Logger.Warn("Xmpp Server Connect Error");
                Logger.Info(GetServerInfo);

                Logger.Error(exp.Message.TraceMethod(), exp);
                return OperationStatus.CreateFromException("Connect xmpp server error.\n " +
                                                           exp.Message, exp);
            }
            catch (Exception exp)
            {
                Logger.Warn("Xmpp Server Connect Error");
                Logger.Info(GetServerInfo);
                return OperationStatus.CreateFromException("Connect xmpp server error.\n " + GetServerInfo
                    , exp);
            }
        }

        public OperationStatus SendMessage(List<string> recipients, string message)
        {
            try
            {
                var optStatus = Connected;
                message = message
                            .RegReplace("\n", Environment.NewLine)
                            .RegReplace(@"\\n",Environment.NewLine);
                Logger.Info("SendMessage: " + optStatus.Message);
                optStatus.Message = "Message: " + message;
                optStatus.Message = "Send to: ";
                foreach (var to in recipients.Select(
                    GetJid
                    ))
                {
                    optStatus.Message = to.ToString();
                    _xmppClient.SendMessage(to.GetJid, message, type: MessageType.Chat); //,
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