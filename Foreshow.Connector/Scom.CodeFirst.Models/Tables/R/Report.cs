namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Report")]
    public partial class Report
    {
        public Guid ReportId { get; set; }

        [Required]
        [StringLength(256)]
        public string ReportName { get; set; }

        public Guid? ReportTarget { get; set; }

        public byte ReportAccessibility { get; set; }

        public bool ReportVisible { get; set; }

        public Guid ManagementPackId { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }

        public string Definition { get; set; }

        public string ParameterBlock { get; set; }

        public Guid? ReportDefinition { get; set; }

        public virtual ManagedType ManagedType { get; set; }

        public virtual ManagementPack ManagementPack { get; set; }
    }
}
