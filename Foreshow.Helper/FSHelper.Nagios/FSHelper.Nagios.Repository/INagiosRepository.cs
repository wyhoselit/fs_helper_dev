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
        NagiosServicePerformanceViews GetAllPerformanceData { get; }
        NagiosServiceStateViews GetAllServiceData { get; }

        string AssemblyFileVersion { get; }

        List<NagiosServicePerformanceRawView> GetPerformanceRawViews();

        List<NagiosServicePerformanceRawView> GetPerformanceRawViews(NagiosServiceStateFilter filter);

        NagiosServicePerformanceViews GetPerformanceViews();

        NagiosServicePerformanceViews GetPerformanceViews(NagiosServiceStateFilter filter);

        NagiosServiceStateViews GetServiceStateViews();

        NagiosServiceStateViews GetServiceStateViews(NagiosServiceStateFilter filter);
    }
}
