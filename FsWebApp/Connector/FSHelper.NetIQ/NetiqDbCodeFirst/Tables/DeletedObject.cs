namespace NetiqDbCodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DeletedObject")]
    public partial class DeletedObject
    {
        [Key]
        [Column(Order = 0)]
        public string ServerName { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(3000)]
        public string FullObjPath { get; set; }
    }
}
