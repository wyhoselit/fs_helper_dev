namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("UserRoleUserAssignment")]
    public partial class UserRoleUserAssignment
    {
        [Key]
        [Column(Order = 0)]
        public Guid UserRoleId { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long UserId { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long ScopeId { get; set; }

        public virtual UserRole UserRole { get; set; }

        public virtual UserRoleScopeHandle UserRoleScopeHandle { get; set; }

        public virtual UserRoleUser UserRoleUser { get; set; }
    }
}
