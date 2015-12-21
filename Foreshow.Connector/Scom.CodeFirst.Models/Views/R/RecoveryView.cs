namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("RecoveryView")]
    public partial class RecoveryView
    {
        [Key]
        [Column(Order = 0)]
        public Guid Id { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string Name { get; set; }

        [Key]
        [Column(Order = 2)]
        public Guid ManagementPackId { get; set; }

        [Key]
        [Column(Order = 3)]
        public byte Accessibility { get; set; }

        [Key]
        [Column(Order = 4)]
        public byte Enabled { get; set; }

        [Key]
        [Column(Order = 5)]
        public Guid TargetMonitoringClassId { get; set; }

        [Key]
        [Column(Order = 6)]
        public Guid MonitorId { get; set; }

        [Key]
        [Column(Order = 7)]
        public bool ResetMonitor { get; set; }

        public byte? ExecuteOnState { get; set; }

        public Guid? MonitoringDiagnosticId { get; set; }

        [Key]
        [Column(Order = 8)]
        public bool Remotable { get; set; }

        [Key]
        [Column(Order = 9)]
        public byte Category { get; set; }

        [Key]
        [Column(Order = 10)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Timeout { get; set; }

        [Key]
        [Column(Order = 11)]
        public DateTime TimeAdded { get; set; }

        [Key]
        [Column(Order = 12)]
        public DateTime LastModified { get; set; }

        public string DisplayName { get; set; }

        [StringLength(3)]
        public string LanguageCode { get; set; }

        public string Description { get; set; }
    }
}
