namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TaskStaging")]
    public partial class TaskStaging
    {
        [Key]
        public Guid TaskId { get; set; }

        [Required]
        [StringLength(256)]
        public string TaskName { get; set; }

        public Guid? ManagementPackId { get; set; }

        public Guid TargetManagedEntityType { get; set; }

        [Required]
        [StringLength(100)]
        public string TaskCategory { get; set; }

        public byte TaskAccessibility { get; set; }

        public bool TaskEnabled { get; set; }

        public Guid? RunLocation { get; set; }

        public bool? CanSuspend { get; set; }

        public bool? CanCancel { get; set; }

        public Guid? RunAs { get; set; }

        public int TimeOut { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }

        public bool TaskRemotable { get; set; }
    }
}
