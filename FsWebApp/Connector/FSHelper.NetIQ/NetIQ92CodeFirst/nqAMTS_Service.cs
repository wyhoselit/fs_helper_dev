namespace NetIQ92CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class nqAMTS_Service
    {
        [Key]
        [Column(Order = 0)]
        public int ServiceID { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string MachineName { get; set; }

        [StringLength(256)]
        public string FQDNName { get; set; }

        [StringLength(256)]
        public string Version { get; set; }

        [Key]
        [Column(Order = 2)]
        public bool Status { get; set; }
    }
}
