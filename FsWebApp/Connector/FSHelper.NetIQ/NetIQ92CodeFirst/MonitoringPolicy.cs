namespace NetIQ92CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MonitoringPolicy")]
    public partial class MonitoringPolicy
    {
        public int MonitoringPolicyID { get; set; }

        public int ViewID { get; set; }

        public int ObjID { get; set; }

        public int VirtualKSID { get; set; }

        public int? ModificationTime { get; set; }

        public int? NumberOfRetry { get; set; }

        public int? Status { get; set; }

        public int? CCPolicyID { get; set; }

        [StringLength(128)]
        public string CreateUser { get; set; }
    }
}
