namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MonitorCausalityRule")]
    public partial class MonitorCausalityRule
    {
        [Key]
        [Column(Order = 0)]
        public Guid MonitorCausalityRuleId { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string MonitorCausalityRuleName { get; set; }

        [Key]
        [Column(Order = 2)]
        public Guid MonitorId { get; set; }

        [Key]
        [Column(Order = 3)]
        public Guid MonitorOperationalStateId { get; set; }

        [Key]
        [Column(Order = 4)]
        public Guid ManagementPackId { get; set; }

        [Key]
        [Column(Order = 5)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int CausalProbability { get; set; }

        [Key]
        [Column(Order = 6)]
        public Guid CausedBy { get; set; }

        [Key]
        [Column(Order = 7)]
        public DateTime TimeAdded { get; set; }

        [Key]
        [Column(Order = 8)]
        public DateTime LastModified { get; set; }

        public virtual ManagementPack ManagementPack { get; set; }

        public virtual Monitor Monitor { get; set; }

        public virtual MonitorOperationalState MonitorOperationalState { get; set; }
    }
}
