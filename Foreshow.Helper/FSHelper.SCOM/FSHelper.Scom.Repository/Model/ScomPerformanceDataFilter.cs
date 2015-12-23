using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FSHelper.Scom.Repository.Model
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
