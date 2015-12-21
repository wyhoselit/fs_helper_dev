namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ReportParameterControlStaging")]
    public partial class ReportParameterControlStaging
    {
        [Key]
        [Column(Order = 0)]
        public Guid ReportParameterControlId { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string ReportParameterControlName { get; set; }

        [Key]
        [Column(Order = 2)]
        public Guid ManagementPackId { get; set; }

        [Key]
        [Column(Order = 3)]
        public byte ReportParameterControlAccessibility { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }
    }
}
