namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Azman_SQLRole
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int uid { get; set; }

        public int? ObjectID { get; set; }

        public byte? ObjectType { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(64)]
        public string SQLRoleName { get; set; }

        public byte? RoleType { get; set; }
    }
}
