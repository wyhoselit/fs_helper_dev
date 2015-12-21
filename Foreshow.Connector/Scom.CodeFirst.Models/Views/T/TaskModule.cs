namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TaskModule")]
    public partial class TaskModule
    {
        [Key]
        [Column(Order = 0)]
        public Guid TaskModuleId { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string TaskModuleName { get; set; }

        [Key]
        [Column(Order = 2)]
        public byte TaskModuleRole { get; set; }

        [Key]
        [Column(Order = 3)]
        public Guid ModuleTypeId { get; set; }

        [Key]
        [Column(Order = 4)]
        public Guid TaskId { get; set; }

        public Guid? TargetTypeId { get; set; }

        [Key]
        [Column(Order = 5)]
        public string TaskModuleConfiguration { get; set; }

        [Key]
        [Column(Order = 6)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int TaskModuleOrder { get; set; }
    }
}
