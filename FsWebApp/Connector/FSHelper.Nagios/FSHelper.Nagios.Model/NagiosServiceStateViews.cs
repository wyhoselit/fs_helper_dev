using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FSHelper.Nagios.Model;

namespace FSHelper.Nagios.Model
{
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
