namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("UserRole")]
    public partial class UserRole
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public UserRole()
        {
            UserRoleConsoleTasks = new HashSet<UserRoleConsoleTask>();
            UserRoleDashboardReferences = new HashSet<UserRoleDashboardReference>();
            UserRoleGroupTypes = new HashSet<UserRoleGroupType>();
            UserRoleScopeHandles = new HashSet<UserRoleScopeHandle>();
            UserRoleTasks = new HashSet<UserRoleTask>();
            UserRoleTemplates = new HashSet<UserRoleTemplate>();
            UserRoleUserAssignments = new HashSet<UserRoleUserAssignment>();
            UserRoleViews = new HashSet<UserRoleView>();
        }

        public Guid UserRoleId { get; set; }

        [Required]
        [StringLength(255)]
        public string UserRoleName { get; set; }

        public Guid ProfileId { get; set; }

        public bool IsSystem { get; set; }

        public bool IsScopeFixed { get; set; }

        public DateTime LastModified { get; set; }

        [StringLength(255)]
        public string LastModifiedBy { get; set; }

        public bool IsHidden { get; set; }

        public virtual Profile Profile { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<UserRoleConsoleTask> UserRoleConsoleTasks { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<UserRoleDashboardReference> UserRoleDashboardReferences { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<UserRoleGroupType> UserRoleGroupTypes { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<UserRoleScopeHandle> UserRoleScopeHandles { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<UserRoleTask> UserRoleTasks { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<UserRoleTemplate> UserRoleTemplates { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<UserRoleUserAssignment> UserRoleUserAssignments { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<UserRoleView> UserRoleViews { get; set; }
    }
}
