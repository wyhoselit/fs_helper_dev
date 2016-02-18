namespace NetiqDbCodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ComponentVersionHistory")]
    public partial class ComponentVersionHistory
    {
        public int ComponentVersionHistoryID { get; set; }

        public Guid? AuthoritativeID { get; set; }

        [StringLength(512)]
        public string ComponentName { get; set; }

        [StringLength(512)]
        public string MachineName { get; set; }

        [StringLength(50)]
        public string Version { get; set; }

        [StringLength(30)]
        public string HotFix { get; set; }

        public string SoftwareXML { get; set; }

        public DateTime? DateApplied { get; set; }

        public DateTime? DateMoved { get; set; }

        public int? Status { get; set; }

        [Column(TypeName = "timestamp")]
        [MaxLength(8)]
        [Timestamp]
        public byte[] tStamp { get; set; }
    }
}
