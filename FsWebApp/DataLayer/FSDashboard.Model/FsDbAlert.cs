using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsDashboard.Model
{
    [Serializable]
    public class FsDbAlert : DashboardData
    {
        public string AlertStringName { get; set; }
        public string AlertStringDescription { get; set; }
        //public string Owner { get; set; }
        public ResolutionState ResolutionState { get; set; }
        public byte Priority { get; set; }
        public AlertState Severity { get; set; }
        public int RepeatCount { get; set; }
        public string ResolvedBy { get; set; }
        public DateTime? TimeRaised { get; set; }
        public DateTime TimeAdded { get; set; }
        public DateTime LastModified { get; set; }
        public string LastModifiedBy { get; set; }
        public DateTime? TimeResolved { get; set; }
        public DateTime TimeResolutionStateLastModified { get; set; }
        
    }
}
