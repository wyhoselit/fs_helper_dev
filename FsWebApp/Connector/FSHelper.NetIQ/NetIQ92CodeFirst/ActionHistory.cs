namespace NetIQ92CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ActionHistory")]
    public partial class ActionHistory
    {
        [Key]
        public int AHID { get; set; }

        public int ActionID { get; set; }

        public int OwnerJobID { get; set; }

        public int ActionIdx { get; set; }

        public int? EventID { get; set; }

        [StringLength(256)]
        public string KSName { get; set; }

        public int LogTime { get; set; }

        [StringLength(40)]
        public string Operation { get; set; }

        public int ModificationTime { get; set; }

        [StringLength(128)]
        public string MachineName { get; set; }

        public int? ReservedInteger1 { get; set; }

        [StringLength(255)]
        public string ReservedVarchar { get; set; }
    }
}
