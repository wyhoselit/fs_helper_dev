namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class WindowsWorkflowTaskJobStatu
    {
        [Key]
        [Column(Order = 0)]
        public Guid RuleId { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid BatchId { get; set; }

        public Guid? BaseManagedEntityId { get; set; }

        public string DataItem { get; set; }

        public string ErrorMessage { get; set; }

        [Key]
        [Column(Order = 2)]
        public DateTime LastModified { get; set; }

        public DateTime? DataItemLastModified { get; set; }

        public bool? Processed { get; set; }

        [Key]
        [Column(Order = 3)]
        public long RowId { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
