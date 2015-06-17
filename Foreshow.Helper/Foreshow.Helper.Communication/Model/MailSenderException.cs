using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Foreshow.Helper.Communication.Model
{
    /// <summary>
    /// The exception class using for MailSender exceptions
    /// </summary>
    [Serializable]
    public sealed class MailSenderException :Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MailSenderException"/> class.
        /// </summary>
        /// <param name="message">The message that describes the error.</param>
        public MailSenderException(string message):base(message)
        {
            
        }
    }
}
