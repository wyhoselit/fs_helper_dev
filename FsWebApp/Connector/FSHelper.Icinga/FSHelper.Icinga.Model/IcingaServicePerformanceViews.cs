using System.Collections.Generic;

namespace FSHelper.Icinga.Model
{

    #region

    #endregion

    public class IcingaServicePerformanceViews : List<IcingaServicePerformanceView>
    {
        public IcingaServicePerformanceViews()
        {
        }

        public IcingaServicePerformanceViews(IEnumerable<IcingaServicePerformanceView> icingaPerfList)
        {
            AddRange(icingaPerfList);
        }

        public IcingaServicePerformanceViews(params IcingaServicePerformanceView[] performanceViews)
        {
            AddRange(performanceViews);
        }
    }
}