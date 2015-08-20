using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using S22.Xmpp.Im;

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
                Jid = rosterItem.Jid.ToString()
            })
            .ToList();
        } 
    }
}
