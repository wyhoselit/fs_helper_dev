#region

using Sharp.Xmpp.Client;

#endregion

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