namespace NetiqDbCodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("KSHistory")]
    public partial class KSHistory
    {
        [Key]
        public int LogID { get; set; }

        public int KSID { get; set; }

        [Required]
        [StringLength(256)]
        public string Name { get; set; }

        [StringLength(40)]
        public string Operation { get; set; }

        [MaxLength(85)]
        public byte[] UserID { get; set; }

        public int LogTime { get; set; }

        public int? VersID { get; set; }

        [StringLength(20)]
        public string BuildID { get; set; }

        public int? SourceID { get; set; }

        [StringLength(255)]
        public string LogComment { get; set; }

        public int ModificationTime { get; set; }

        public int? ReservedInteger1 { get; set; }

        [StringLength(255)]
        public string ReservedVarchar { get; set; }
    }
}
