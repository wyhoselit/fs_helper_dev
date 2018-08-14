namespace NetIQ92CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class CC_CommandExecuted
    {
        [Key]
        public Guid CommandID { get; set; }

        public DateTime ModificationTime { get; set; }

        [StringLength(255)]
        public string ReservedChar1 { get; set; }

        public int? ReservedInteger1 { get; set; }
    }
}
