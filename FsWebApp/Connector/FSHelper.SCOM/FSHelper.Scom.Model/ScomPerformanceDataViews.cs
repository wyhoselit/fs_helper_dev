namespace FSHelper.Scom.Model
{
    #region

    using System.Collections.Generic;

    using Foreshow.Helper;

    #endregion

    public class ScomPerformanceDataViews : List<ScomPerformanceDataView>
    {
        public ScomPerformanceDataViews()
        {
        }

        public ScomPerformanceDataViews(IEnumerable<ScomPerformanceDataView> scomPerfList)
        {
            if (scomPerfList.IsNull())
            {
                return;
            }

            AddRange(scomPerfList);
        }

        public ScomPerformanceDataViews(params ScomPerformanceDataView[] perfViews)
        {
            if (perfViews.IsNull())
            {
                return;
            }
            AddRange(perfViews);
        }
    }
}