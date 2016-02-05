namespace FSHelper.Nagios.Model
{
    #region

    using System.Collections.Generic;

    #endregion

    public class NagiosServiceStateViews : List<NagiosServiceStateView>
    {
        public NagiosServiceStateViews()
        {
        }

        public NagiosServiceStateViews(IEnumerable<NagiosServiceStateView> nagiosServiceList)
        {
            AddRange(nagiosServiceList);
        }

        public NagiosServiceStateViews(params NagiosServiceStateView[] services)
        {
            AddRange(services);
        }
    }
}