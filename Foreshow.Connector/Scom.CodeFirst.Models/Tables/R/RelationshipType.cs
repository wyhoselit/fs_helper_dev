namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("RelationshipType")]
    public partial class RelationshipType
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public RelationshipType()
        {
            Profiles = new HashSet<Profile>();
            CausalityReferenceRelations = new HashSet<CausalityReferenceRelation>();
            CmdbInstanceSubscriptionStates = new HashSet<CmdbInstanceSubscriptionState>();
            ProfileOperationImplicitScopes = new HashSet<ProfileOperationImplicitScope>();
            RelationshipType1 = new HashSet<RelationshipType>();
            RelationshipTypeProperties = new HashSet<RelationshipTypeProperty>();
        }

        public Guid RelationshipTypeId { get; set; }

        [Required]
        [StringLength(256)]
        public string RelationshipTypeName { get; set; }

        public Guid? BaseRelationshipTypeId { get; set; }

        public Guid SourceManagedTypeId { get; set; }

        public Guid TargetManagedTypeId { get; set; }

        public Guid ManagementPackId { get; set; }

        public bool IsAbstract { get; set; }

        public byte Accessibility { get; set; }

        public bool IsSealed { get; set; }

        public bool IsCycleOk { get; set; }

        [StringLength(128)]
        public string RelationshipTypeTableName { get; set; }

        [StringLength(128)]
        public string RelationshipTypeViewName { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }

        [StringLength(255)]
        public string ModifiedBy { get; set; }

        [StringLength(256)]
        public string SourceName { get; set; }

        public Guid? SourceId { get; set; }

        [StringLength(256)]
        public string TargetName { get; set; }

        public Guid? TargetId { get; set; }

        public int? SourceMaxCardinality { get; set; }

        public int? TargetMaxCardinality { get; set; }

        public int? SourceMinCardinality { get; set; }

        public int? TargetMinCardinality { get; set; }

        public bool IsMembership { get; set; }

        public bool IsContainment { get; set; }

        public bool IsHosting { get; set; }

        public virtual ManagedType ManagedType { get; set; }

        public virtual ManagedType ManagedType1 { get; set; }

        public virtual ManagementPack ManagementPack { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Profile> Profiles { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CausalityReferenceRelation> CausalityReferenceRelations { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CmdbInstanceSubscriptionState> CmdbInstanceSubscriptionStates { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ProfileOperationImplicitScope> ProfileOperationImplicitScopes { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<RelationshipType> RelationshipType1 { get; set; }

        public virtual RelationshipType RelationshipType2 { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<RelationshipTypeProperty> RelationshipTypeProperties { get; set; }
    }
}
