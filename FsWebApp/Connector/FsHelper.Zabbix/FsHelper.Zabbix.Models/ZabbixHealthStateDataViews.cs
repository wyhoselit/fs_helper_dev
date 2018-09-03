using System.Collections.Generic;
using System.Linq;
using Foreshow.Helper;

namespace FsHelper.Zabbix.Models
{
    public class ZabbixHealthStateDataViews : List<ZabbixHealthStateDataView>
    {
        public ZabbixHealthStateDataViews()
        {
        }

        public ZabbixHealthStateDataViews(IEnumerable<ZabbixHealthStateDataView> views)
        {
            if (views.IsNull() && !views.Any())
            {
                return;
            }
            AddRange(views);
        }

        public ZabbixHealthStateDataViews(params ZabbixHealthStateDataView[] stateViews)
        {
            if (stateViews.IsNull() && !stateViews.Any())
            {
                return;
            }

            AddRange(stateViews);
        }
    }
}