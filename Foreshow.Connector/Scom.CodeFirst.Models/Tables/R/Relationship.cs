namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Relationship")]
    public partial class Relationship
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Relationship()
        {
            DiscoverySourceToRelationships = new HashSet<DiscoverySourceToRelationship>();
        }

        public Guid RelationshipId { get; set; }

        public Guid SourceEntityId { get; set; }

        public Guid TargetEntityId { get; set; }

        public Guid RelationshipTypeId { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity1 { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<DiscoverySourceToRelationship> DiscoverySourceToRelationships { get; set; }
    }
}
