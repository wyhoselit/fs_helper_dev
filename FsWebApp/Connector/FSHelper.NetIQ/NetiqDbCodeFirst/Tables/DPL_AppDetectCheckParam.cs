namespace NetiqDbCodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class DPL_AppDetectCheckParam
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IDCheckType { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(400)]
        public string Key { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(1024)]
        public string Value { get; set; }
    }
}
