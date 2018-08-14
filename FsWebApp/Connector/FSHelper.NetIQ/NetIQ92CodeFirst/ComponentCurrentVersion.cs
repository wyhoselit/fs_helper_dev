namespace NetIQ92CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ComponentCurrentVersion")]
    public partial class ComponentCurrentVersion
    {
        [Key]
        [Column(Order = 0)]
        public Guid AuthoritativeID { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string ComponentName { get; set; }

        [Key]
        [Column(Order = 2)]
        public string MachineName { get; set; }

        [StringLength(50)]
        public string Version { get; set; }

        [StringLength(30)]
        public string HotFix { get; set; }

        public string SoftwareXML { get; set; }

        public DateTime? DateApplied { get; set; }

        public DateTime ModificationTime { get; set; }

        public int? Status { get; set; }

        public bool? IsDeleted { get; set; }

        [Column(TypeName = "timestamp")]
        [MaxLength(8)]
        [Timestamp]
        public byte[] tStamp { get; set; }
    }
}
