namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("InternalJobHistory")]
    public partial class InternalJobHistory
    {
        [Key]
        [Column(Order = 0)]
        public long InternalJobHistoryId { get; set; }

        [Key]
        [Column(Order = 1)]
        public DateTime TimeStarted { get; set; }

        public DateTime? TimeFinished { get; set; }

        [Key]
        [Column(Order = 2)]
        public byte StatusCode { get; set; }

        [Key]
        [Column(Order = 3)]
        public string Command { get; set; }

        public string Comment { get; set; }
    }
}
