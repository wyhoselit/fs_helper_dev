namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("StateView")]
    public partial class StateView
    {
        public Guid? StateId { get; set; }

        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid MonitorId { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(256)]
        public string MonitorName { get; set; }

        public Guid? OperationalState { get; set; }

        [StringLength(256)]
        public string OperationalStateName { get; set; }

        public byte? HealthState { get; set; }

        public DateTime? LastModified { get; set; }

        public Guid? ParentMonitorId { get; set; }

        [Key]
        [Column(Order = 3)]
        public bool IsDependencyMonitor { get; set; }

        public Guid? RelationshipTypeId { get; set; }

        public Guid? MemberMonitorId { get; set; }

        [Key]
        [Column(Order = 4)]
        public Guid TargetManagedEntityType { get; set; }
    }
}
