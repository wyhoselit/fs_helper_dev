namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ReportParameterControl")]
    public partial class ReportParameterControl
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public ReportParameterControl()
        {
            ReportParameterControlImplementations = new HashSet<ReportParameterControlImplementation>();
        }

        public Guid ReportParameterControlId { get; set; }

        [Required]
        [StringLength(256)]
        public string ReportParameterControlName { get; set; }

        public Guid ManagementPackId { get; set; }

        public byte ReportParameterControlAccessibility { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }

        public virtual ManagementPack ManagementPack { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ReportParameterControlImplementation> ReportParameterControlImplementations { get; set; }
    }
}
