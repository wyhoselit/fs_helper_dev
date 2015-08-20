using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using S22.Xmpp.Client;

namespace Foreshow.Helper.Communication.Xmpp
{
    public interface IXmppSetting
    {
        string Hostname { get; }
        string SenderMail { get; }
        string SenderPassword { get; }
        int Port { get; }
        bool Tls { get; }
        XmppClient XmppClient { get; }
    }
}
