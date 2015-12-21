namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("UserRoleGroupType")]
    public partial class UserRoleGroupType
    {
        [Key]
        [Column(Order = 0)]
        public Guid UserRoleId { get; set; }

        public Guid? GroupId { get; set; }

        public Guid? TypeId { get; set; }

        public Guid? PropertyId { get; set; }

        public Guid? RelationshipTypeId { get; set; }

        public byte? RelationshipEndpoint { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ScopeType { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long ScopeId { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }

        public virtual ManagedType ManagedType { get; set; }

        public virtual ManagedTypeProperty ManagedTypeProperty { get; set; }

        public virtual UserRole UserRole { get; set; }

        public virtual UserRoleScopeHandle UserRoleScopeHandle { get; set; }
    }
}
