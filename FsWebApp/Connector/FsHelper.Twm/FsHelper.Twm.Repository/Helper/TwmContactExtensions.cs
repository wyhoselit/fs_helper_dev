using System.Collections.Generic;
using System.Linq;
using Foreshow.Helper;
using FsHelper.Twm.Repository.Model;
using FsHelper.Twm.Repository.ViewModel;

namespace FsHelper.Twm.Repository.Helper
{
    public static class TwmContactExtensions
    {
        public static  List<TwmContactView> ToContactViews (this List<TwmContact> contact)
        {
            return contact.Select(c => new TwmContactView(c)).ToList();

        }
        public static List<TwmContact> ToContactList(this SortedList<string, TwmContact> twmFormat)
        {
            return twmFormat.Select(s => s.Value).ToList();
        }


        public static List<TwmContact> JsonToTwmContacts(this string twmFormat)
        {
            //http://forums.asp.net/t/1934999.aspx?Convert+any+json+string+to+an+array+or+object+in+c+
            return twmFormat.FromJson<SortedList<string, TwmContact>>().ToContactList();
        }

        public static List<TwmContactView> ToContactViewList(this SortedList<string, TwmContact> twmFormat)
        {
            return twmFormat.Select(s => new TwmContactView(s.Value)).ToList();
        }

        public static List<TwmContactView> JsonToTwmContactViews(this string twmFormat)
        {
            //http://forums.asp.net/t/1934999.aspx?Convert+any+json+string+to+an+array+or+object+in+c+
            return twmFormat.FromJson<SortedList<string, TwmContact>>().ToContactViewList();
        }
    }
}