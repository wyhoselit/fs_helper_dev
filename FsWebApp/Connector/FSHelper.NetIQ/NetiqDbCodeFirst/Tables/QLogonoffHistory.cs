namespace NetiqDbCodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("QLogonoffHistory")]
    public partial class QLogonoffHistory
    {
        [Key]
        public int QLogHID { get; set; }

        [MaxLength(85)]
        public byte[] UserID { get; set; }

        public int Type { get; set; }

        [Required]
        [StringLength(128)]
        public string MachineName { get; set; }

        public int? OnoffType { get; set; }

        public int? LogTime { get; set; }
    }
}
