namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Profile")]
    public partial class Profile
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Profile()
        {
            ProfileOperations = new HashSet<ProfileOperation>();
            UserRoles = new HashSet<UserRole>();
        }

        public Guid ProfileId { get; set; }

        [Required]
        [StringLength(255)]
        public string ProfileName { get; set; }

        public bool HasSingleUserRole { get; set; }

        public bool IsImplicitProfile { get; set; }

        public Guid? RelationshipTypeId { get; set; }

        public bool? IsImplicitEndPointSource { get; set; }

        public virtual RelationshipType RelationshipType { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ProfileOperation> ProfileOperations { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<UserRole> UserRoles { get; set; }
    }
}
