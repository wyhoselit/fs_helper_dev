namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("UserRoleTask")]
    public partial class UserRoleTask
    {
        [Key]
        [Column(Order = 0)]
        public Guid UserRoleId { get; set; }

        public Guid? TaskId { get; set; }

        [Key]
        [Column(Order = 1)]
        public bool IsCredentialTask { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long ScopeId { get; set; }

        public virtual Task Task { get; set; }

        public virtual UserRole UserRole { get; set; }

        public virtual UserRoleScopeHandle UserRoleScopeHandle { get; set; }
    }
}
