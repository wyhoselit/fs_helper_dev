namespace NetIQ92CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class nqAMTS_Jobs
    {
        [Key]
        [Column(Order = 0)]
        public int JobID { get; set; }

        public Guid? JobGUID { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string Name { get; set; }

        [StringLength(4000)]
        public string Description { get; set; }

        [Key]
        [Column(Order = 2)]
        public bool IsEnabled { get; set; }

        public bool? IsRunning { get; set; }

        public int? LastRunStatus { get; set; }

        public int? LastRunLog { get; set; }

        public int? CurrentRunLog { get; set; }

        [Key]
        [Column(Order = 3)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int CreateTime { get; set; }

        [Key]
        [Column(Order = 4)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ModificationTime { get; set; }

        [Key]
        [Column(Order = 5)]
        [MaxLength(85)]
        public byte[] AuditUserID { get; set; }
    }
}
