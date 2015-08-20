using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Foreshow.Helper.Communication.Xmpp
{
    public class Contact
    {
        public string Jid { get; set; }
        public string Name { get; set; }

        public IList<string> Groups { get; set; } 
    }
}
