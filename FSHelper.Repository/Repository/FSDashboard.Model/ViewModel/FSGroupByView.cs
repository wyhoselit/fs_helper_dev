using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsDashboard.Model
{
    public class FsGroupByView
    {
        public FsGroupByView()
        {
            ModificationTime = DateTime.Now;
            TotalCount = 0;
            MaintenanceCount = 0;
            AlertState = 0;
            IsMaintenance = false;
        }
        public string GroupByName { get; set; }
        public int? AlertState { get; set; }

        public string AlertStateColor { get; set; }

        public DateTime ModificationTime { get; set; }

        public int TotalCount { get; set; }

        public int MaintenanceCount { get; set; }
        public bool? IsMaintenance { get; set; }

        public List<FsHealthStateView> HealthStateView { get; set; }

        public List<FsPerformanceView> PerformanceView { get; set; }

        public List<AlertAnalysisView> AlertAnalysisView { get; set; }

    }
}
