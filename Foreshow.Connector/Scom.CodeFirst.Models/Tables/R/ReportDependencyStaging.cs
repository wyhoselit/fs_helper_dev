namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ReportDependencyStaging")]
    public partial class ReportDependencyStaging
    {
        [Key]
        [Column(Order = 0)]
        public Guid ReportElementId { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid ReferencedElementId { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(256)]
        public string ReferencedElementType { get; set; }

        [Key]
        [Column(Order = 3)]
        public Guid ManagementPackId { get; set; }

        public Guid? ReferenceDomain { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }
    }
}
