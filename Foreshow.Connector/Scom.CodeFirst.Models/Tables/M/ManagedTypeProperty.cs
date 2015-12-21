namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ManagedTypeProperty")]
    public partial class ManagedTypeProperty
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public ManagedTypeProperty()
        {
            ProfileOperationImplicitScopes = new HashSet<ProfileOperationImplicitScope>();
            UserRoleGroupTypes = new HashSet<UserRoleGroupType>();
        }

        public Guid ManagedTypePropertyId { get; set; }

        public Guid ManagedTypeId { get; set; }

        [Required]
        [StringLength(256)]
        public string ManagedTypePropertyName { get; set; }

        public bool IsPrimaryKey { get; set; }

        public bool? IsCaseSensitive { get; set; }

        public byte PropertyType { get; set; }

        public int? PropertyLength { get; set; }

        public int? PropertyMinLength { get; set; }

        public byte? PropertyScale { get; set; }

        [StringLength(128)]
        public string ColumnName { get; set; }

        public int? ColumnOrder { get; set; }

        public Guid ManagementPackId { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }

        [StringLength(255)]
        public string ModifiedBy { get; set; }

        public bool? Required { get; set; }

        public bool? IsAutoIncrement { get; set; }

        public bool? Optimized { get; set; }

        public int? MinValue { get; set; }

        public int? MaxValue { get; set; }

        [StringLength(255)]
        public string RegEx { get; set; }

        public Guid? EnumTypeId { get; set; }

        [StringLength(2000)]
        public string DefaultValue { get; set; }

        public virtual ManagedType ManagedType { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ProfileOperationImplicitScope> ProfileOperationImplicitScopes { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<UserRoleGroupType> UserRoleGroupTypes { get; set; }
    }
}
