#region

using System.Collections.Generic;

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
    }
}