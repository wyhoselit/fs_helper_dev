using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FSHelper.Scom.Repository.Model
{
    public class ScomDbPerformanceDataLastDataView
    {
        public ScomDbRuleView RuleView { get; set; }

        public ScomDbManagedEntityGenericView EntityGenericView { get; set; }

        public ScomDbPerformanceCounterView PerformanceCounterView { get; set; }

        public ScomDbPerformanceDataInsertView PerformanceDataInsertView { get; set; }

    }
}
