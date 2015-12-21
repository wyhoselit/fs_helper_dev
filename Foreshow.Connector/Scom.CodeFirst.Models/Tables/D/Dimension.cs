namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Dimension")]
    public partial class Dimension
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Dimension()
        {
            FactDimensions = new HashSet<FactDimension>();
        }

        public Guid DimensionId { get; set; }

        [Required]
        [StringLength(256)]
        public string DimensionName { get; set; }

        public Guid ManagementPackId { get; set; }

        public byte Accessibility { get; set; }

        public Guid? Extends { get; set; }

        public bool? Reconcile { get; set; }

        public byte HierarchySupport { get; set; }

        public bool InferredDimension { get; set; }

        public Guid TargetId { get; set; }

        public Guid? Template { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }

        public virtual ManagementPack ManagementPack { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<FactDimension> FactDimensions { get; set; }
    }
}
