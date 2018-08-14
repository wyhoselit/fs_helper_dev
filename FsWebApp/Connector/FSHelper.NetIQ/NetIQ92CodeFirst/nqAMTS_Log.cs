namespace NetIQ92CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class nqAMTS_Log
    {
        [Key]
        [Column(Order = 0)]
        public int LogID { get; set; }

        [Key]
        [Column(Order = 1)]
        public string Host { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int LogStart { get; set; }

        [Key]
        [Column(Order = 3)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ModificationTime { get; set; }

        [Key]
        [Column(Order = 4)]
        public Guid TaskGUID { get; set; }

        [Key]
        [Column(Order = 5)]
        [MaxLength(85)]
        public byte[] AuditUserID { get; set; }

        [Key]
        [Column(Order = 6)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int LogEnd { get; set; }
    }
}
