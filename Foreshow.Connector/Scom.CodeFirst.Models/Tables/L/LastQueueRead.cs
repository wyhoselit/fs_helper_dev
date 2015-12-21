namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("LastQueueRead")]
    public partial class LastQueueRead
    {
        [Key]
        [Column(Order = 0)]
        public string QueueName { get; set; }

        [Key]
        [Column(Order = 1)]
        public DateTime ReadTime { get; set; }
    }
}
