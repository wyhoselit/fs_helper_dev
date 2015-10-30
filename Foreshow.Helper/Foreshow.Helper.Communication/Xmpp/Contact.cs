// --------------------------------------------------------------------------------------------------------------------
// <copyright file="Contact.cs" company="">
//   
// </copyright>
// <summary>
//   The contact.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.Communication.Xmpp
{
    #region

    using System.Collections.Generic;

    using Sharp.Xmpp;

    #endregion

    /// <summary>
    /// The contact.
    /// </summary>
    public class Contact
    {
        /// <summary>
        /// Gets or sets the jid.
        /// </summary>
        public string Jid { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the subscription state.
        /// </summary>
        public string SubscriptionState { get; set; }

        /// <summary>
        /// Gets or sets the groups.
        /// </summary>
        public IList<string> Groups { get; set; }

        /// <summary>
        /// Gets the get jid.
        /// </summary>
        public virtual Jid GetJid
        {
            get
            {
                return new Jid(Jid);
            }
        }

        /// <summary>
        /// The to string.
        /// </summary>
        /// <returns>
        /// The <see cref="string"/>.
        /// </returns>
        public override string ToString()
        {
            return "Name(id)<State>: {0}({1})<{2}>".FormatString(Name, Jid, SubscriptionState);
        }
    }
}