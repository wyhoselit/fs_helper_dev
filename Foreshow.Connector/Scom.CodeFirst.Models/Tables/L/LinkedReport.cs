namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("LinkedReport")]
    public partial class LinkedReport
    {
        public Guid LinkedReportId { get; set; }

        [Required]
        [StringLength(256)]
        public string LinkedReportName { get; set; }

        public Guid BaseReportId { get; set; }

        public Guid? Target { get; set; }

        public byte Accessibility { get; set; }

        public bool Visible { get; set; }

        public Guid ManagementPackId { get; set; }

        public string ParameterBlock { get; set; }

        public string Parameters { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }

        public virtual ManagementPack ManagementPack { get; set; }
    }
}
