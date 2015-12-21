namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MonitorOperationalStateStaging")]
    public partial class MonitorOperationalStateStaging
    {
        [Key]
        [Column(Order = 0)]
        public Guid MonitorOperationalStateId { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string MonitorOperationalStateName { get; set; }

        [Key]
        [Column(Order = 2)]
        public Guid MonitorId { get; set; }

        [Key]
        [Column(Order = 3)]
        public Guid MonitorTypeStateId { get; set; }

        [Key]
        [Column(Order = 4)]
        public byte HealthState { get; set; }

        [Key]
        [Column(Order = 5)]
        public Guid ManagementPackId { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }
    }
}
