namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("RecoveryStaging")]
    public partial class RecoveryStaging
    {
        [Key]
        [Column(Order = 0)]
        public Guid RecoveryId { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string RecoveryName { get; set; }

        [Key]
        [Column(Order = 2)]
        public Guid ManagementPackId { get; set; }

        [Key]
        [Column(Order = 3)]
        public byte RecoveryAccessibility { get; set; }

        [Key]
        [Column(Order = 4)]
        public byte RecoveryEnabled { get; set; }

        [Key]
        [Column(Order = 5)]
        public Guid RecoveryTarget { get; set; }

        [Key]
        [Column(Order = 6)]
        public Guid RecoveryMonitor { get; set; }

        [Key]
        [Column(Order = 7)]
        public bool ResetMonitor { get; set; }

        public byte? ExecuteOnState { get; set; }

        public Guid? ExecuteOnDiagnostic { get; set; }

        [Key]
        [Column(Order = 8)]
        public bool RecoveryRemotable { get; set; }

        [Key]
        [Column(Order = 9)]
        public byte RecoveryCategory { get; set; }

        [Key]
        [Column(Order = 10)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int TimeOut { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }
    }
}
