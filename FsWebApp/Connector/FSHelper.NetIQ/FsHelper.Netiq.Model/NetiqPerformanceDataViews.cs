using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsHelper.Netiq.Model
{
    using Foreshow.Helper;

    public class NetiqPerformanceDataViews : List<NetiqPerformanceDataView>
    {
        public NetiqPerformanceDataViews()
        {
            
        }

        public NetiqPerformanceDataViews(IEnumerable<NetiqPerformanceDataView> perfList )
        {
            if (perfList.IsNull())
            {
                return;
            }
            AddRange(perfList);
        }

        public NetiqPerformanceDataViews(params NetiqPerformanceDataView[] perfList)
        {
            if (perfList.IsNull())
            {
                return;
            }

            AddRange(perfList);
        }

    }
}
