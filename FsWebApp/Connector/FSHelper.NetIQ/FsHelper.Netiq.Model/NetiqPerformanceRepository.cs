namespace FsHelper.Netiq.Model
{
    using System.Collections.Generic;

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
            this.AddRange(perfList);
        }

        public NetiqPerformanceDataViews(params NetiqPerformanceDataView[] perfList)
        {
            if (perfList.IsNull())
            {
                return;
            }

            this.AddRange(perfList);
        }

    }
}