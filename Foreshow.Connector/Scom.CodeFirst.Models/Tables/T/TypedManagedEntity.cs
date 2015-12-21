namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TypedManagedEntity")]
    public partial class TypedManagedEntity
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TypedManagedEntity()
        {
            DiscoverySources = new HashSet<DiscoverySource>();
            DiscoverySourceToTypedManagedEntities = new HashSet<DiscoverySourceToTypedManagedEntity>();
        }

        public Guid TypedManagedEntityId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid ManagedTypeId { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime LastModified { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<DiscoverySource> DiscoverySources { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<DiscoverySourceToTypedManagedEntity> DiscoverySourceToTypedManagedEntities { get; set; }
    }
}
