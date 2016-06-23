using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsHelper.SiteScope.Model
{
    public  class SiteScopePerformanceDataViews: List<SiteScopePerformanceDataView>
    {
        public SiteScopePerformanceDataViews()
        {
            
        }

        public SiteScopePerformanceDataViews(IEnumerable<SiteScopePerformanceDataView> data)
        {
            if (data == null) return;
            AddRange(data);
        }

        public SiteScopePerformanceDataViews(params SiteScopePerformanceDataView[] dataView)
        {
            if (dataView == null) return;
            AddRange(dataView);
        }
    }
}
