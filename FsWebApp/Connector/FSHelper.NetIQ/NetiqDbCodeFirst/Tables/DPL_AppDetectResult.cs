namespace NetiqDbCodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class DPL_AppDetectResult
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IDAppDetect { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid AuthoritativeID { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(1)]
        public string Result { get; set; }

        [StringLength(256)]
        public string MachineName { get; set; }

        [StringLength(256)]
        public string Platform { get; set; }

        [Key]
        [Column(Order = 3)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ModificationTime { get; set; }
    }
}
