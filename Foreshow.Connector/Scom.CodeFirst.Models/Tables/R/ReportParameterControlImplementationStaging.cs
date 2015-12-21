namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ReportParameterControlImplementationStaging")]
    public partial class ReportParameterControlImplementationStaging
    {
        [Key]
        [Column(Order = 0)]
        public Guid ReportParameterControlImplementationId { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid ReportParameterControlId { get; set; }

        [Key]
        [Column(Order = 2)]
        public Guid ManagementPackId { get; set; }

        [Key]
        [Column(Order = 3)]
        public byte Platform { get; set; }

        [Key]
        [Column(Order = 4)]
        [StringLength(256)]
        public string Assembly { get; set; }

        [Key]
        [Column(Order = 5)]
        [StringLength(256)]
        public string Type { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }
    }
}
