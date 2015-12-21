using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FSHelper.Scom.Repository.Model
{
    using Foreshow.Helper;

    public class ScomPerformanceDataViews : List<ScomPerformanceDataView>
    {
        public ScomPerformanceDataViews()
        {}

        public ScomPerformanceDataViews(IEnumerable<ScomPerformanceDataView> scomPerfList)
        {
          if(scomPerfList.IsNull()) return;

          AddRange(scomPerfList);  
        }

        public ScomPerformanceDataViews(params ScomPerformanceDataView[] perfViews)
        {
            if (perfViews.IsNull()) return;
            AddRange(perfViews);
        }
    }
}
