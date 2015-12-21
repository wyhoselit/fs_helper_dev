namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DiscoverySource")]
    public partial class DiscoverySource
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public DiscoverySource()
        {
            DiscoverySourceToRelationships = new HashSet<DiscoverySourceToRelationship>();
            DiscoverySourceToTypedManagedEntities = new HashSet<DiscoverySourceToTypedManagedEntity>();
        }

        public Guid DiscoverySourceId { get; set; }

        public byte DiscoverySourceType { get; set; }

        public Guid? DiscoveryRuleId { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime TimeGeneratedOfLastSnapshot { get; set; }

        public Guid? BoundManagedEntityId { get; set; }

        public Guid? ConnectorId { get; set; }

        public virtual TypedManagedEntity TypedManagedEntity { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<DiscoverySourceToRelationship> DiscoverySourceToRelationships { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<DiscoverySourceToTypedManagedEntity> DiscoverySourceToTypedManagedEntities { get; set; }
    }
}
