using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using log4net;
using S22.Xmpp.Client;

namespace Foreshow.Helper.Communication.Xmpp
{
    public class XmppSetting :IXmppSetting
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public XmppSetting( string hostname,
            string senderMail, string senderPassword)
        {
            Hostname = hostname;
            SenderMail = senderMail;
            SenderPassword = senderPassword;
            Port = 5222;
            Tls = true;
        }
        public XmppSetting(
            string senderMail, string senderPassword)
        {
            SenderMail = senderMail;
            SenderPassword = senderPassword;
            Port = 5222;
            Tls = true;
        }

        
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
                    
                    return new XmppClient(Hostname
                        ,SenderMail
                        ,SenderPassword
                        ,Port
                        ,Tls
                        );
                }
                catch (Exception exp)
                {
                    Logger.Error("XmppClient Create Error.", exp);
                    Logger.Info("Sender: {0}, Port: {1}, Tls: {2}"
                                .FormatString(
                                SenderMail,Port,Tls
                                ));
                    return null;
                }
                
            }
        }

        public string SenderMail { get; private set; }

        public string SenderPassword { get; private set; }

        public int Port { get; private set; }

        public bool Tls { get; private set; }

        public string Hostname { get; private set; }
    }
}
