namespace NetiqDbCodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("JobHistory")]
    public partial class JobHistory
    {
        [Key]
        public int JHID { get; set; }

        public int? JobID { get; set; }

        [StringLength(256)]
        public string KSName { get; set; }

        public int? Status { get; set; }

        public int LogTime { get; set; }

        [StringLength(40)]
        public string Operation { get; set; }

        [Required]
        [MaxLength(85)]
        public byte[] UserID { get; set; }

        public int? VersID { get; set; }

        [StringLength(20)]
        public string BuildID { get; set; }

        public int? SourceID { get; set; }

        public int ModificationTime { get; set; }

        [StringLength(128)]
        public string MachineName { get; set; }

        public int? ReservedInteger1 { get; set; }

        [StringLength(255)]
        public string ReservedVarchar { get; set; }
    }
}
