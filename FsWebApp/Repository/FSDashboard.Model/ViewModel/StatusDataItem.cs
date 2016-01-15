using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsDashboard.Model.ViewModel
{
    using Foreshow.Helper;

    public class StatusDataItem
    {
        public string DisplayName { get; set; }

        public Type ItemType { get; set; }

        public int MappingId { get; set; }

        public uint Quality { get; set; }

        public DateTime TimeStamp { get; set; }

        public object Value { get; set; }

        public override string ToString()
        {
            return this.ToJson();
        }
    }
}
