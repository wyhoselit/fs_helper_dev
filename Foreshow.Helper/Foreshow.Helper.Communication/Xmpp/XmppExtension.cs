#region

using System.Collections.Generic;
using System.Linq;
using Sharp.Xmpp.Im;

#endregion

namespace Foreshow.Helper.Communication.Xmpp
{
    public static class XmppExtension
    {
        public static List<Contact> ToContacts(this Roster roster)
        {
            return roster.Select(rosterItem => new Contact
            {
                Groups = rosterItem.Groups.ToList(),
                Name = rosterItem.Name,
                Jid = rosterItem.Jid.ToString(),
                SubscriptionState = rosterItem.SubscriptionState.ToString()
            })
                .ToList();
        }
    }
}