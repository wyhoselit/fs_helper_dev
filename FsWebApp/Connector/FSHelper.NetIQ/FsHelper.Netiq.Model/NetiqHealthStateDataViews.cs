namespace FsHelper.Netiq.Model
{
    #region

    using System.Collections.Generic;
    using System.Linq;

    using Foreshow.Helper;

    #endregion

    public class NetiqHealthStateDataViews : List<NetiqHealthStateDataView>
    {
        public NetiqHealthStateDataViews()
        {
        }

        public NetiqHealthStateDataViews(IEnumerable<NetiqHealthStateDataView> views)
        {
            if (views.IsNull() && !views.Any())
            {
                return;
            }
            this.AddRange(views);
        }

        public NetiqHealthStateDataViews(params NetiqHealthStateDataView[] stateViews)
        {
            if (stateViews.IsNull() && !stateViews.Any())
            {
                return;
            }

            this.AddRange(stateViews);
        }
    }
}