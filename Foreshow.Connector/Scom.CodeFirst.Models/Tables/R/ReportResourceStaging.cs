namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ReportResourceStaging")]
    public partial class ReportResourceStaging
    {
        [Key]
        [Column(Order = 0)]
        public Guid ReportResourceId { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string ReportResourceName { get; set; }

        [Key]
        [Column(Order = 2)]
        public Guid ManagementPackId { get; set; }

        [Key]
        [Column(Order = 3)]
        public byte Accessibility { get; set; }

        [Key]
        [Column(Order = 4)]
        public byte[] ReportResourceData { get; set; }

        [StringLength(256)]
        public string MIMEType { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }
    }
}
