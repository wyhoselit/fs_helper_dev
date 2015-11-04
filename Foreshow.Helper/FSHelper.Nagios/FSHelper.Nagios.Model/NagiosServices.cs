using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FSHelper.Nagios.Model;

namespace FSHelper.Nagios.Model
{
    public class NagiosServices : List<NagiosService>
    {
        public NagiosServices()
        {
            
        }

        public NagiosServices(IEnumerable<NagiosService> nagiosServiceList)
        {
            AddRange(nagiosServiceList);
        }
        public NagiosServices(params NagiosService[] services)
        {
            AddRange(services);
        }
    }
}
