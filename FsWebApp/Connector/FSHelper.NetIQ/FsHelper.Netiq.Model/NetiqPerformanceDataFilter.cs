using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsHelper.Netiq.Model
{
    class NetiqPerformanceDataFilter :NetiqPerformanceDataView
    {
        public NetiqPerformanceDataFilter()
        {
            SplitBy = "|";
        }

        public string SplitBy { get; set; }
    }
}
