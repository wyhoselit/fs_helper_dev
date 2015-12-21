namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ReportParameterControlImplementation")]
    public partial class ReportParameterControlImplementation
    {
        public Guid ReportParameterControlImplementationId { get; set; }

        public Guid ReportParameterControlId { get; set; }

        public Guid ManagementPackId { get; set; }

        public byte Platform { get; set; }

        [Required]
        [StringLength(256)]
        public string Assembly { get; set; }

        [Required]
        [StringLength(256)]
        public string Type { get; set; }

        public DateTime TimeAdded { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }

        public DateTime LastModified { get; set; }

        public virtual ReportParameterControl ReportParameterControl { get; set; }
    }
}
