namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DiagnosticStaging")]
    public partial class DiagnosticStaging
    {
        [Key]
        [Column(Order = 0)]
        public Guid DiagnosticId { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string DiagnosticName { get; set; }

        [Key]
        [Column(Order = 2)]
        public Guid ManagementPackId { get; set; }

        [Key]
        [Column(Order = 3)]
        public byte DiagnosticAccessibility { get; set; }

        [Key]
        [Column(Order = 4)]
        public byte DiagnosticEnabled { get; set; }

        [Key]
        [Column(Order = 5)]
        public Guid DiagnosticTarget { get; set; }

        [Key]
        [Column(Order = 6)]
        public Guid DiagnosticMonitor { get; set; }

        public byte? ExecuteOnState { get; set; }

        [Key]
        [Column(Order = 7)]
        public bool DiagnosticRemotable { get; set; }

        [Key]
        [Column(Order = 8)]
        public byte DiagnosticCategory { get; set; }

        [Key]
        [Column(Order = 9)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int TimeOut { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }
    }
}
