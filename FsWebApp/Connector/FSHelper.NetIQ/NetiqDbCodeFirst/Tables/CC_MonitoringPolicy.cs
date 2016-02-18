namespace NetiqDbCodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class CC_MonitoringPolicy
    {
        [Key]
        [Column(Order = 0)]
        public int CCMPID { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int LocalMGID { get; set; }

        [StringLength(256)]
        public string KSGName { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IsDeleted { get; set; }

        public int? NumberOfRetry { get; set; }

        public int? KeepExistingJob { get; set; }

        public int? KSGChecksum { get; set; }

        public int? ReservedInteger1 { get; set; }

        [StringLength(50)]
        public string ReservedVarchar1 { get; set; }

        public virtual CC_ManagementGroup CC_ManagementGroup { get; set; }
    }
}
