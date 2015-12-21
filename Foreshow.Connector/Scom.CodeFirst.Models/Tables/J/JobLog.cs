namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("JobLog")]
    public partial class JobLog
    {
        public Guid JobLogId { get; set; }

        public long JobInternalId { get; set; }

        public byte Level { get; set; }

        [StringLength(256)]
        public string Source { get; set; }

        [StringLength(1000)]
        public string Message { get; set; }

        public DateTime TimeGenerated { get; set; }

        public DateTime TimeAdded { get; set; }

        public virtual JobStatu JobStatu { get; set; }
    }
}
