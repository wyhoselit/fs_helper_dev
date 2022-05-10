using System.Collections.Generic;
using System.Linq;

namespace FoglightHelper.Model
{
    public class FoglightItemHostGroup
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
        public int AlarmTotalCount { get; set; } = 0;
        public int AlarmFatalCount { get; set; } = 0;
        public int AlarmCriticalCount { get; set; } = 0;
        public int AlarmWarningCount { get; set; } = 0;
        public int AlarmAggregateFatalCount { get; set; } = 0;
        public int AlarmAggregateTotalCount { get; set; } = 0;
        public int AlarmAggregateCriticalCount { get; set; } = 0;
        public int AlarmAggregateWarningCount { get; set; } = 0;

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