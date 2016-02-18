namespace NetiqDbCodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("EventHistory")]
    public partial class EventHistory
    {
        [Key]
        public int EHID { get; set; }

        public int EventID { get; set; }

        [MaxLength(85)]
        public byte[] UserID { get; set; }

        public int? LogTime { get; set; }

        [StringLength(40)]
        public string Operation { get; set; }

        public int? Status { get; set; }

        public int? ModificationTime { get; set; }

        [StringLength(128)]
        public string MachineName { get; set; }

        public int? ReservedInteger1 { get; set; }

        [StringLength(255)]
        public string ReservedVarchar { get; set; }
    }
}
