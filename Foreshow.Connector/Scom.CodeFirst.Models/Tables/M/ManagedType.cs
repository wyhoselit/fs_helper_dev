namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ManagedType")]
    public partial class ManagedType
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public ManagedType()
        {
            Causes = new HashSet<Cause>();
            CmdbInstanceSubscriptionStates = new HashSet<CmdbInstanceSubscriptionState>();
            ManagedType1 = new HashSet<ManagedType>();
            ManagedTypeProperties = new HashSet<ManagedTypeProperty>();
            Modules = new HashSet<Module>();
            Monitors = new HashSet<Monitor>();
            ProfileOperationImplicitScopes = new HashSet<ProfileOperationImplicitScope>();
            RelationshipTypes = new HashSet<RelationshipType>();
            RelationshipTypes1 = new HashSet<RelationshipType>();
            Reports = new HashSet<Report>();
            Tasks = new HashSet<Task>();
            TypeProjections = new HashSet<TypeProjection>();
            UserRoleGroupTypes = new HashSet<UserRoleGroupType>();
            Views = new HashSet<View>();
        }

        public Guid ManagedTypeId { get; set; }

        [Required]
        [StringLength(256)]
        public string TypeName { get; set; }

        public Guid? BaseManagedTypeId { get; set; }

        public Guid ManagementPackId { get; set; }

        public bool IsHosted { get; set; }

        public bool IsAbstract { get; set; }

        public byte Accessibility { get; set; }

        public bool IsSingleton { get; set; }

        public bool IsSealed { get; set; }

        public bool IsDeleted { get; set; }

        [StringLength(128)]
        public string ManagedTypeTableName { get; set; }

        [StringLength(128)]
        public string ManagedTypeViewName { get; set; }

        public Guid? ParentFolderId { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime PolicyTimestamp { get; set; }

        public DateTime LastModified { get; set; }

        [StringLength(255)]
        public string ModifiedBy { get; set; }

        public bool? IsExtensionType { get; set; }

        public string SearchableXML { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Cause> Causes { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CmdbInstanceSubscriptionState> CmdbInstanceSubscriptionStates { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ManagedType> ManagedType1 { get; set; }

        public virtual ManagedType ManagedType2 { get; set; }

        public virtual ManagementPack ManagementPack { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ManagedTypeProperty> ManagedTypeProperties { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Module> Modules { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Monitor> Monitors { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ProfileOperationImplicitScope> ProfileOperationImplicitScopes { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<RelationshipType> RelationshipTypes { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<RelationshipType> RelationshipTypes1 { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Report> Reports { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Task> Tasks { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TypeProjection> TypeProjections { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<UserRoleGroupType> UserRoleGroupTypes { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<View> Views { get; set; }
    }
}
