namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ReportStaging")]
    public partial class ReportStaging
    {
        [Key]
        [Column(Order = 0)]
        public Guid ReportId { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string ReportName { get; set; }

        public Guid? ReportTarget { get; set; }

        [Key]
        [Column(Order = 2)]
        public byte ReportAccessibility { get; set; }

        [Key]
        [Column(Order = 3)]
        public bool ReportVisible { get; set; }

        [Key]
        [Column(Order = 4)]
        public Guid ManagementPackId { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }

        public string Definition { get; set; }

        public string ParameterBlock { get; set; }

        public Guid? ReportDefinition { get; set; }
    }
}
