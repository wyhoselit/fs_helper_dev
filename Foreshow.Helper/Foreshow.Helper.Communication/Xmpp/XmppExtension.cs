// --------------------------------------------------------------------------------------------------------------------
// <copyright file="XmppExtension.cs" company="">
//   
// </copyright>
// <summary>
//   The xmpp extension.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.Communication.Xmpp
{
    #region

    using System.Collections.Generic;
    using System.Linq;

    using Sharp.Xmpp;
    using Sharp.Xmpp.Im;

    #endregion

    /// <summary>
    /// The xmpp extension.
    /// </summary>
    public static class XmppExtension
    {
        /// <summary>
        /// The to contacts.
        /// </summary>
        /// <param name="roster">
        /// The roster.
        /// </param>
        /// <returns>
        /// The <see cref="List"/>.
        /// </returns>
        public static List<Contact> ToContacts(this Roster roster)
        {
            return
                roster.Select(
                    rosterItem =>
                    new Contact
                        {
                            Groups = rosterItem.Groups.ToList(), 
                            Name = rosterItem.Name, 
                            Jid = rosterItem.Jid.ToString(), 
                            SubscriptionState = rosterItem.SubscriptionState.ToString()
                        }).ToList();
        }

        /// <summary>
        /// The to contact.
        /// </summary>
        /// <param name="jid">
        /// The jid.
        /// </param>
        /// <param name="name">
        /// The name.
        /// </param>
        /// <returns>
        /// The <see cref="Contact"/>.
        /// </returns>
        public static Contact ToContact(this Jid jid, string name)
        {
            return new Contact { Jid = jid.ToString(), Name = name };
        }
    }
}