namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ReportResource")]
    public partial class ReportResource
    {
        public Guid ReportResourceId { get; set; }

        [Required]
        [StringLength(256)]
        public string ReportResourceName { get; set; }

        public Guid ManagementPackId { get; set; }

        public byte Accessibility { get; set; }

        [Required]
        public byte[] ReportResourceData { get; set; }

        [StringLength(256)]
        public string MIMEType { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }

        public virtual ManagementPack ManagementPack { get; set; }
    }
}
