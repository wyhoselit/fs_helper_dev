namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ReportDependency")]
    public partial class ReportDependency
    {
        [Key]
        [Column(Order = 0)]
        public Guid ReportElementId { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid ReferencedElementId { get; set; }

        [Required]
        [StringLength(256)]
        public string ReferencedElementType { get; set; }

        public Guid ManagementPackId { get; set; }

        public Guid? ReferenceDomain { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }

        public virtual ManagementPack ManagementPack { get; set; }
    }
}
