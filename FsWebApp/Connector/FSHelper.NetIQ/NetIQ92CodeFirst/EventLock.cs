namespace NetIQ92CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("EventLock")]
    public partial class EventLock
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int a { get; set; }
    }
}
