namespace NetiqDbCodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class DPL_AppDetection
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IDAppDetect { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(400)]
        public string AppUniqueName { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(400)]
        public string AppName { get; set; }

        [Key]
        [Column(Order = 3)]
        public bool Blocker { get; set; }

        [StringLength(1024)]
        public string FriendlyName { get; set; }

        [StringLength(1024)]
        public string Description { get; set; }
    }
}
