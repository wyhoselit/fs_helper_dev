namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("JobLogView")]
    public partial class JobLogView
    {
        [Key]
        [Column(Order = 0)]
        public Guid JobId { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid JobLogId { get; set; }

        [Key]
        [Column(Order = 2)]
        public byte Level { get; set; }

        [StringLength(256)]
        public string Source { get; set; }

        [StringLength(1000)]
        public string Message { get; set; }

        [Key]
        [Column(Order = 3)]
        public DateTime TimeGenerated { get; set; }

        [Key]
        [Column(Order = 4)]
        public DateTime TimeAdded { get; set; }
    }
}
