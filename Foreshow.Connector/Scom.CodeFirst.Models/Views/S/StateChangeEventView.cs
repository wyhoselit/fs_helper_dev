namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("StateChangeEventView")]
    public partial class StateChangeEventView
    {
        [Key]
        [Column(Order = 0)]
        public Guid StateChangeEventId { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid StateId { get; set; }

        [Key]
        [Column(Order = 2)]
        public Guid BaseManagedEntityId { get; set; }

        [Key]
        [Column(Order = 3)]
        public Guid MonitorId { get; set; }

        [Key]
        [Column(Order = 4)]
        public byte NewHealthState { get; set; }

        public Guid? NewOperationalState { get; set; }

        [Key]
        [Column(Order = 5)]
        public byte OldHealthState { get; set; }

        public Guid? OldOperationalState { get; set; }

        public string Context { get; set; }

        [Key]
        [Column(Order = 6)]
        public DateTime TimeGenerated { get; set; }

        [Key]
        [Column(Order = 7)]
        public DateTime TimeAdded { get; set; }
    }
}
