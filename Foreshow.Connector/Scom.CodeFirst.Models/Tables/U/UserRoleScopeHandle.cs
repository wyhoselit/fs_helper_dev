namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("UserRoleScopeHandle")]
    public partial class UserRoleScopeHandle
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public UserRoleScopeHandle()
        {
            UserRoleConsoleTasks = new HashSet<UserRoleConsoleTask>();
            UserRoleDashboardReferences = new HashSet<UserRoleDashboardReference>();
            UserRoleGroupTypes = new HashSet<UserRoleGroupType>();
            UserRoleTasks = new HashSet<UserRoleTask>();
            UserRoleTemplates = new HashSet<UserRoleTemplate>();
            UserRoleUserAssignments = new HashSet<UserRoleUserAssignment>();
            UserRoleViews = new HashSet<UserRoleView>();
        }

        public Guid UserRoleId { get; set; }

        public Guid? GroupId { get; set; }

        [Key]
        public long ScopeId { get; set; }

        public virtual UserRole UserRole { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<UserRoleConsoleTask> UserRoleConsoleTasks { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<UserRoleDashboardReference> UserRoleDashboardReferences { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<UserRoleGroupType> UserRoleGroupTypes { get; set; }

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
