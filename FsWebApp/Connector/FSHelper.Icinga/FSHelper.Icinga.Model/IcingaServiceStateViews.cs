using System.Collections.Generic;

namespace FSHelper.Icinga.Model
{

    #region

    #endregion

    public class IcingaServiceStateViews : List<IcingaServiceStateView>
    {
        public IcingaServiceStateViews()
        {
        }

        public IcingaServiceStateViews(IEnumerable<IcingaServiceStateView> service)
        {
            AddRange(service);
        }

        public IcingaServiceStateViews(params IcingaServiceStateView[] services)
        {
            AddRange(services);
        }
    }
}