using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsHelper.Twm.Repository.Helper
{
    using Foreshow.Helper;

    using FsHelper.Twm.Repository.Model;

    public static class TwmContactExtensions
    {
        public static string AdminPhone(this TwmContact contact)
        {
            return "".Add(
                       "{0}:{1}".FormatString(contact.Adm1, contact.Adm1_Phone),
                       "{0}:{1}".FormatString(contact.Adm2, contact.Adm2_Phone)
                       );
        }

        public static List<TwmContact> ToContactList(this SortedList<string, TwmContact> twmFormat)
        {
            return twmFormat.Select(s => s.Value).ToList();

        }

        public static List<TwmContact> JsonToTWmContacts(this string twmFormat)
        {
        //http://forums.asp.net/t/1934999.aspx?Convert+any+json+string+to+an+array+or+object+in+c+
            return twmFormat.FromJson<SortedList<string, TwmContact>>().ToContactList();
        } 
    }
}
