namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MonitorOverrideStaging")]
    public partial class MonitorOverrideStaging
    {
        [Key]
        [Column(Order = 0)]
        public Guid MonitorOverrideId { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string OverrideName { get; set; }

        [Key]
        [Column(Order = 2)]
        public Guid MonitorId { get; set; }

        [Key]
        [Column(Order = 3)]
        public Guid OverrideableParameterId { get; set; }

        [Key]
        [Column(Order = 4)]
        public Guid TypeContext { get; set; }

        public Guid? InstanceContext { get; set; }

        [Key]
        [Column(Order = 5)]
        public string Value { get; set; }

        [Key]
        [Column(Order = 6)]
        public bool Enforced { get; set; }

        [Key]
        [Column(Order = 7)]
        public Guid ManagementPackId { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }
    }
}
