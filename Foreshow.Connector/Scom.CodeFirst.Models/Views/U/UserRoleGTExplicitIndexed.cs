namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("UserRoleGTExplicitIndexed")]
    public partial class UserRoleGTExplicitIndexed
    {
        [Key]
        [Column(Order = 0)]
        public Guid UserRoleId { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long ScopeId { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ScopeType { get; set; }

        public Guid? GroupId { get; set; }

        public Guid? TypeId { get; set; }
    }
}
