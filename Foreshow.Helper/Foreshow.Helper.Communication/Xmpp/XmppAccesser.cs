#region

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Foreshow.Helper.Model;
using log4net;
using S22.Xmpp;
using S22.Xmpp.Client;
using S22.Xmpp.Im;

#endregion

namespace Foreshow.Helper.Communication.Xmpp
{
    public class XmppAccesser : IDisposable
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private readonly XmppClient _xmppClient;

        public XmppAccesser(string username, string password)
        {
            var xmppSetting = new XmppSetting(username, password);
            _xmppClient = xmppSetting.XmppClient;
        }

        public XmppAccesser(string hostname, string username, string password)
        {
            var xmppSetting = new XmppSetting(hostname, username, password);
            _xmppClient = xmppSetting.XmppClient;
        }

        public XmppAccesser(string hostname, int port, string username, string password)
        {
            var xmppSetting = new XmppSetting(hostname, username, password)
                                {
                                    Port = port
                                };
            _xmppClient = xmppSetting.XmppClient;
        }

        public XmppAccesser(IXmppSetting xmppSetting)
        {
            _xmppClient = xmppSetting.XmppClient;
        }

        public List<Contact> Contacts
        {
            get
            {
                _xmppClient.Connect();
                return _xmppClient
                    .GetRoster()
                    .ToContacts();
            }
        }

        public void Dispose()
        {
            if (_xmppClient.Connected)
                _xmppClient.Close();
        }

        public OperationStatus SendMessage(string recipients, string message)
        {
            return SendMessage(recipients, message, ',');
        }

        public OperationStatus SendMessage(string recipients, string message, char split = ',')
        {
            return SendMessage(recipients.Split(split).ToList(), message);
        }

        public OperationStatus SendMessage(List<string> recipients, string message)
        {
            var optStatus = new OperationStatus {Status = true};
            try
            {
                using (var xmpp = _xmppClient)
                {
                    xmpp.Connect();
                    Logger.Debug("Connected as " + xmpp.Jid);

                    foreach (var to in recipients.Select(
                        recipient => new Jid(recipient)
                        ))
                    {
                        optStatus.Message += "\n\t Send to: " + to;
                        xmpp.SendMessage(to, message, type: MessageType.Groupchat); //,
                    }
                }

                return optStatus;
            }
            catch (XmppErrorException xmpErr)
            {
                Logger.Error("".TraceMethod(), xmpErr);
                return OperationStatus.CreateFromException("".TraceMethod(), xmpErr);
            }
            catch (XmppException xmpExp)
            {
                Logger.Error("".TraceMethod(), xmpExp);
                return OperationStatus.CreateFromException("".TraceMethod(), xmpExp);
            }
            catch (Exception exp)
            {
                Logger.Error("".TraceMethod(), exp);
                return OperationStatus.CreateFromException("".TraceMethod(), exp);
            }
        }
    }
}