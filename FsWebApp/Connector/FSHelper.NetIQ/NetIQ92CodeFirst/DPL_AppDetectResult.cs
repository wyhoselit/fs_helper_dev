namespace NetIQ92CodeFirst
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
        public Guid AppUniqueName { get; set; }

        [Key]
        [Column(Order = 1)]
        public string MachineName { get; set; }

        [Key]
        [Column(Order = 2)]
        public Guid AuthoritativeID { get; set; }

        [StringLength(40)]
        public string Platform { get; set; }

        [StringLength(1)]
        public string Result { get; set; }

        public int? ModificationTime { get; set; }

        public bool? IsDeleted { get; set; }

        [Column(TypeName = "timestamp")]
        [MaxLength(8)]
        [Timestamp]
        public byte[] tStamp { get; set; }
    }
}
