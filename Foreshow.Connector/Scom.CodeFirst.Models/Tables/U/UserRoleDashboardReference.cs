namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("UserRoleDashboardReference")]
    public partial class UserRoleDashboardReference
    {
        [Key]
        [Column(Order = 0)]
        public Guid UserRoleId { get; set; }

        public Guid? DashboardReferenceId { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long ScopeId { get; set; }

        public virtual ComponentReference ComponentReference { get; set; }

        public virtual UserRole UserRole { get; set; }

        public virtual UserRoleScopeHandle UserRoleScopeHandle { get; set; }
    }
}
