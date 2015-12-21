namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MaintenanceModeView")]
    public partial class MaintenanceModeView
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [Key]
        [Column(Order = 1)]
        public bool IsInMaintenanceMode { get; set; }

        [Key]
        [Column(Order = 2)]
        public DateTime StartTime { get; set; }

        [Key]
        [Column(Order = 3)]
        public DateTime ScheduledEndTime { get; set; }

        public DateTime? EndTime { get; set; }

        [Key]
        [Column(Order = 4)]
        public byte ReasonCode { get; set; }

        [StringLength(1000)]
        public string Comments { get; set; }

        [Key]
        [Column(Order = 5)]
        [StringLength(200)]
        public string User { get; set; }

        [Key]
        [Column(Order = 6)]
        public DateTime LastModified { get; set; }
    }
}
