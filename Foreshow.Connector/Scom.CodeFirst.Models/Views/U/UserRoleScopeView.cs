namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("UserRoleScopeView")]
    public partial class UserRoleScopeView
    {
        [Key]
        [Column(Order = 0)]
        public Guid UserRoleId { get; set; }

        public Guid? GroupId { get; set; }

        public Guid? TypeId { get; set; }

        public Guid? PropertyId { get; set; }

        [Key]
        [Column(Order = 1)]
        public byte RelationshipEndpoint { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ScopeType { get; set; }

        [Key]
        [Column(Order = 3)]
        public Guid OperationId { get; set; }

        [Key]
        [Column(Order = 4)]
        [StringLength(255)]
        public string OperationName { get; set; }

        [Key]
        [Column(Order = 5)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long ScopeId { get; set; }

        public Guid? AllInstancesOfTypeId { get; set; }
    }
}
