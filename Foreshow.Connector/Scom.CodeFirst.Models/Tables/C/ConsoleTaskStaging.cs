namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ConsoleTaskStaging")]
    public partial class ConsoleTaskStaging
    {
        [Key]
        [Column(Order = 0)]
        public Guid ConsoleTaskId { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string ConsoleTaskName { get; set; }

        [Key]
        [Column(Order = 2)]
        public Guid ManagementPackId { get; set; }

        public Guid? TargetId { get; set; }

        [Key]
        [Column(Order = 3)]
        public byte ConsoleTaskAccessibility { get; set; }

        [Key]
        [Column(Order = 4)]
        public bool ConsoleTaskEnabled { get; set; }

        [StringLength(255)]
        public string ConsoleTaskApplication { get; set; }

        public string ConsoleTaskParameters { get; set; }

        public string ConsoleTaskWorkingDirectory { get; set; }

        [Key]
        [Column(Order = 5)]
        public bool RequireOutput { get; set; }

        [Key]
        [Column(Order = 6)]
        public byte Category { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }

        public Guid? Assembly { get; set; }

        [StringLength(256)]
        public string Handler { get; set; }

        public string Criteria { get; set; }
    }
}
