namespace NetIQ92CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("KSAudit")]
    public partial class KSAudit
    {
        [Key]
        public int LogID { get; set; }

        [Required]
        [StringLength(256)]
        public string Name { get; set; }

        public int KSID { get; set; }

        public int? VersID { get; set; }

        public int? SourceID { get; set; }

        [StringLength(20)]
        public string BuildID { get; set; }

        [StringLength(64)]
        public string Operation { get; set; }

        [StringLength(128)]
        public string UserName { get; set; }

        public int? LogTime { get; set; }

        [StringLength(256)]
        public string LogComment { get; set; }
    }
}
