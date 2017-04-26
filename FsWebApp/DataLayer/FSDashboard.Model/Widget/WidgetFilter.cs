using System;
using System.Collections.Generic;
using FsDashboard.Model.ViewModel;

namespace FsDashboard.Model.Widget
{
    [Serializable]
    public class WidgetFilter
    {
        public FilterExpression Expression { get; set; }
        public FsDbHealthStateFilter HealthStateFilter { get; set; }
        public FsDbPerformanceFilter PerformanceFilter { get; set; }
        public FsDbAlertFilter AlertFilter { get; set; }
        public List<WidgetFilter> WigetFilters { get; set; }
        public ApiRequestConfig Config { get; set; }
    }
}