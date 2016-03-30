using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FSHelper.Scom.Model
{
    public class ScomHealthStateDataFilter : ScomHealthStateDataView
    {
        public ScomHealthStateDataFilter()
        {
            SplitBy = " ";
        }
        public string Age { get; set; }
        public string SplitBy { get; set; }
    }
}
