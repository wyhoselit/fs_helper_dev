using System.Collections.Generic;

namespace Foreshow.Helper.FET.Model.Traffic
{
    public class TrafficGroupIDListView
    {
        public string GroupID { get; set; }

        public int Count { get; set; }

        public List<string> NetworkNodeList { get; set; }
    }
}