namespace NetiqDbCodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("SRoleKS")]
    public partial class SRoleK
    {
        public int? RoleID { get; set; }

        [Key]
        [StringLength(256)]
        public string KSCategory { get; set; }

        public virtual SRole SRole { get; set; }
    }
}
