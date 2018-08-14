namespace NetIQ92CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("EventTransition")]
    public partial class EventTransition
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int EventID { get; set; }

        public int? JobID { get; set; }

        [StringLength(255)]
        public string EventMsg { get; set; }

        public virtual Event Event { get; set; }

        public virtual Job Job { get; set; }
    }
}
