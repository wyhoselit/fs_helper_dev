namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("PerformanceCounterSignatureView")]
    public partial class PerformanceCounterSignatureView
    {
        [Key]
        [Column(Order = 0)]
        public Guid Id { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int PerformanceSourceInternalId { get; set; }

        [Key]
        [Column(Order = 2)]
        public Guid MonitoringObjectId { get; set; }

        [Key]
        [Column(Order = 3)]
        public Guid RuleId { get; set; }

        [StringLength(255)]
        public string InstanceName { get; set; }

        [Key]
        [Column(Order = 4)]
        [StringLength(225)]
        public string ObjectName { get; set; }

        [Key]
        [Column(Order = 5)]
        [StringLength(225)]
        public string CounterName { get; set; }

        public double? LastSampledValue { get; set; }

        [Key]
        [Column(Order = 6)]
        public double ScaleFactor { get; set; }

        [Key]
        [Column(Order = 7)]
        [StringLength(10)]
        public string ScaleLegend { get; set; }

        public Guid? PerformanceSignatureId { get; set; }

        public bool? HasSignature { get; set; }

        public Guid? LearningRuleId { get; set; }

        [Key]
        [Column(Order = 8)]
        public Guid ClassId { get; set; }

        public string MonitoringObjectName { get; set; }

        [Key]
        [Column(Order = 9)]
        public string MonitoringObjectDisplayName { get; set; }

        public string MonitoringObjectPath { get; set; }

        [Key]
        [Column(Order = 10)]
        public string MonitoringObjectFullName { get; set; }

        [Key]
        [Column(Order = 11)]
        public DateTime PerformanceCounterLastModified { get; set; }

        public DateTime? PerformanceSignatureTimeAdded { get; set; }
    }
}
