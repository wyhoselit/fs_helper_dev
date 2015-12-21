namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ResourceStore")]
    public partial class ResourceStore
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public ResourceStore()
        {
            DisciplineAssignments = new HashSet<DisciplineAssignment>();
            ResourceStoreAssignments = new HashSet<ResourceStoreAssignment>();
        }

        public Guid ResourceStoreId { get; set; }

        [Required]
        [StringLength(128)]
        public string ResourceStoreName { get; set; }

        [Required]
        [StringLength(128)]
        public string ResourceStoreType { get; set; }

        [StringLength(128)]
        public string ResourceStoreRole { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<DisciplineAssignment> DisciplineAssignments { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ResourceStoreAssignment> ResourceStoreAssignments { get; set; }
    }
}
