using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Foreshow.Helper.FET.Model
{
    public class TrafficGroupIDListView
    {
        public string GroupID { get; set; }
        public int Count { get; set; }
        public List<string> NetworkNodeList { get; set; } 
    }
}
