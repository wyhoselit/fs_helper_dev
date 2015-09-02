#region

using System.Collections.Generic;
using Foreshow.Helper.Communication.Every8dService;
using Sharp.Xmpp;

#endregion

namespace Foreshow.Helper.Communication.Xmpp
{
    public class Contact
    {
        public string Jid { get; set; }
        public string Name { get; set; }
        public string SubscriptionState { get; set; }
        public IList<string> Groups { get; set; }

        public override string ToString()
        {
            return "Name(id)<State>: {0}({1})<{2}>".FormatString(
                Name, Jid, SubscriptionState);
        }

        public virtual Jid GetJid
        {
            get { return new Jid(Jid);}
        }
    }
}