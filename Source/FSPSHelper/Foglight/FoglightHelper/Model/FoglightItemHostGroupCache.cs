using System.Collections.Generic;
using System.Linq;

namespace FoglightHelper.Model
{
    public class FoglightItemHostGroupCache
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Type { get; set; } = "NA";

        public string HostId { get; set; }
        public string Host { get; set; }
        public string HostType { get; set; } = "NA";
        public string DetailId { get; set; }
        public string DetailName { get; set; }

        public string DetailType { get; set; } = "NA";

        //21'0111 add VirtualCenter Info 
        public string VirtualCenter { get; set; }

        public List<string> Groups { get; set; } = new List<string>();
        public string AllGroups => string.Join(",", Groups.Distinct());

        public void AddGroup(string Group)
        {
            if (Groups.All(s => s != Group))
            {
                Groups.Add(Group);
            }
        }
    }
}