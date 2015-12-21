namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class ComponentReference
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public ComponentReference()
        {
            UserRoleDashboardReferences = new HashSet<UserRoleDashboardReference>();
        }

        public Guid ComponentReferenceId { get; set; }

        public Guid ManagementPackId { get; set; }

        public byte ComponentReferenceAccessibility { get; set; }

        [Required]
        [StringLength(256)]
        public string ComponentReferenceName { get; set; }

        public Guid ComponentReferenceTypeId { get; set; }

        public Guid ComponentReferenceParent { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }

        public virtual ManagementPack ManagementPack { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<UserRoleDashboardReference> UserRoleDashboardReferences { get; set; }
    }
}
