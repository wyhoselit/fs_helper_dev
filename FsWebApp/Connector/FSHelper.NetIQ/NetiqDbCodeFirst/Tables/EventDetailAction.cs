namespace NetiqDbCodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("EventDetailAction")]
    public partial class EventDetailAction
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int EventID { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ActionIdx { get; set; }

        [StringLength(256)]
        public string AKPName { get; set; }

        [StringLength(255)]
        public string ActionMsg { get; set; }

        public int Status { get; set; }

        public int? ActionStartTime { get; set; }

        public int? ActionEndTime { get; set; }

        public virtual EventDetail EventDetail { get; set; }
    }
}
