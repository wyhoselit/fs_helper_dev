namespace NetiqDbCodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("rpObjectDispName")]
    public partial class rpObjectDispName
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(40)]
        public string ObjTypeQDBName { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(60)]
        public string ObjTypeDisplayName { get; set; }

        [Key]
        [Column(Order = 2)]
        public string ComponentName { get; set; }
    }
}
