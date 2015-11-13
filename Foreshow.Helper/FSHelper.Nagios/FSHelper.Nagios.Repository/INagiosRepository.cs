using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FSHelper.Nagios.Model;

namespace FSHelper.Nagios.Repository
{
    public  interface INagiosRepository
    {
        NagiosServiceStateViews GetAllPerformanceData { get; }
        NagiosServiceStateViews GetAllServiceData { get; }
    }
}
