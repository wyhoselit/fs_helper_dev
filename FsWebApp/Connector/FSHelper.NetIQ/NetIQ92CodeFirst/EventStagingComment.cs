namespace NetIQ92CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("EventStagingComment")]
    public partial class EventStagingComment
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int EventID { get; set; }

        public int? pEventID { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int NewStatus { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int OrigStatus { get; set; }

        public string EventComment { get; set; }

        public int? EventAckTime { get; set; }

        [MaxLength(85)]
        public byte[] AckAccountSID { get; set; }

        [Key]
        [Column(Order = 3)]
        public bool InProgress { get; set; }
    }
}
