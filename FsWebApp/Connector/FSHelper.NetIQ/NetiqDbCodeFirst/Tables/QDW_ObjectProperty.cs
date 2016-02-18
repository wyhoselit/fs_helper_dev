namespace NetiqDbCodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class QDW_ObjectProperty
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int NQObjID { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(255)]
        public string Property { get; set; }

        [StringLength(255)]
        public string Entry { get; set; }
    }
}
