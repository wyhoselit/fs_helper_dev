namespace NetiqDbCodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class QDW_Map_TypeObjectApp
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(255)]
        public string ParentTypeName { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(255)]
        public string TypeName { get; set; }

        [StringLength(255)]
        public string ApplicationLevel { get; set; }

        [StringLength(255)]
        public string LeafLevel { get; set; }
    }
}
