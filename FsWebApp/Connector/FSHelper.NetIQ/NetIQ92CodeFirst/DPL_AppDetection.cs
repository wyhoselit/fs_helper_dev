namespace NetIQ92CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class DPL_AppDetection
    {
        public int IDAppDetect { get; set; }

        [Key]
        [StringLength(400)]
        public string AppUniqueName { get; set; }

        [StringLength(400)]
        public string AppName { get; set; }

        public bool? Blocker { get; set; }

        [StringLength(1024)]
        public string FriendlyName { get; set; }

        [StringLength(1024)]
        public string Description { get; set; }

        [MaxLength(8)]
        public byte[] tStamp { get; set; }
    }
}
