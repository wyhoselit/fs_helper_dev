namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("UserRoleGroupTypeView")]
    public partial class UserRoleGroupTypeView
    {
        [Key]
        [Column(Order = 0)]
        public Guid UserRoleId { get; set; }

        public Guid? GroupId { get; set; }

        public Guid? TypeId { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid PropertyId { get; set; }

        [Key]
        [Column(Order = 2)]
        public byte RelationshipEndpoint { get; set; }

        [Key]
        [Column(Order = 3)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ScopeType { get; set; }

        [Key]
        [Column(Order = 4)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long ScopeId { get; set; }
    }
}
