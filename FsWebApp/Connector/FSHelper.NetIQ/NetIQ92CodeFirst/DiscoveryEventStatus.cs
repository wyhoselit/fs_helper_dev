namespace NetIQ92CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class DiscoveryEventStatus
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(255)]
        public string AgentName { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(255)]
        public string ViewName { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int tStamp { get; set; }
    }
}
