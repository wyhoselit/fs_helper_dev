using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper;

namespace FsHelper.Netiq.Repository.Helpers
{
    public static class NetiqDbFunctionExtensions
    {

        public static string FnGetModKsNames(this string org)
        {
            return org.Substring(org.IndexOf(':') + 1);
        }
        public static string FnGetRawLegend(this string org)
        {
            if(org.IndexOf("^^") <0 )return org;
            if (org.RegMatch(@"(.*)(\^\^\S+)\s(.*)").Success )
            {
                return org.RegReplace(@"(.*)(\^\^\S+)\s(.*)", "$1 $3");
            }
            if (org.RegMatch(@"(.*)(^^\S+)").Success)
            {
                return org.RegReplace(@"(.*)(\^\^\S+)", "$1");
            }

            return org.Substring(0, org.IndexOf("^^")); 
        }
        public static string FnGetUnitsFromLegend(this string org)
        {
            if (org.IndexOf("^^") < 0)
            {
                //if (org.IndexOf("Status") > 0) return "up-down";
                return string.Empty;
            }
            if (org.RegMatch(@"(.*)\^\^(\S+)\s(.*)").Success)
            {
                return org.RegReplace(@"(.*)\^\^(\S+)\s(.*)", "$2");
            }
            if (org.RegMatch(@"(.*)\^\^(\S+)").Success)
            {
                return org.RegReplace(@"(.*)\^\^(\S+)", "$2");
            }
            return org.Substring(org.IndexOf("^^") + 2);
        }
    }
}
