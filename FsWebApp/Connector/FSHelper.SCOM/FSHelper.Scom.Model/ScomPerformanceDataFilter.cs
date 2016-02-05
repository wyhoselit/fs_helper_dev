using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsHelper.Scom.Model
{
    public class ScomPerformanceDataFilter : ScomPerformanceDataView
    {
        public ScomPerformanceDataFilter()
        {
            SplitBy = "|";
        }
        public string SplitBy { get; set; }
    }
}
