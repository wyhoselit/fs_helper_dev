namespace FSHelper.Nagios.Model
{
    #region

    using System.Collections.Generic;

    #endregion

    public class NagiosServicePerformanceViews : List<NagiosServicePerformanceView>
    {
        public NagiosServicePerformanceViews()
        {
        }

        public NagiosServicePerformanceViews(IEnumerable<NagiosServicePerformanceView> nagiosPerfList)
        {
            AddRange(nagiosPerfList);
        }

        public NagiosServicePerformanceViews(params NagiosServicePerformanceView[] performanceViews)
        {
            AddRange(performanceViews);
        }
    }
}