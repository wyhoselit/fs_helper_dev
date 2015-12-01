using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FSHelper.Nagios.Model;

namespace FSHelper.Nagios.Model
{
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
