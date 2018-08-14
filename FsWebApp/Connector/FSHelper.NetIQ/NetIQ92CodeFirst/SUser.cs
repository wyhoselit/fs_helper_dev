namespace NetIQ92CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("SUser")]
    public partial class SUser
    {
        [Key]
        [Column(Order = 0)]
        public string UserName { get; set; }

        [Key]
        [Column(Order = 1)]
        public string LoginName { get; set; }

        public int RoleID { get; set; }

        public int Status { get; set; }

        public int SQLMode { get; set; }

        public virtual SRole SRole { get; set; }
    }
}
