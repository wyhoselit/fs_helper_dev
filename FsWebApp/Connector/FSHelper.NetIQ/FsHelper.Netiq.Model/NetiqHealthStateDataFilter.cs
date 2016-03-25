using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsHelper.Netiq.Model
{
    public class NetiqHealthStateDataFilter :NetiqHealthStateDataView
    {
        public NetiqHealthStateDataFilter()
        {
            SplitBy = " ";
        }
        public string Age { get; set; }
        public string SplitBy { get; set; }
    }
}
