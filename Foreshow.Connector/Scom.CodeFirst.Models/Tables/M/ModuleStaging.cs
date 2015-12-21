namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ModuleStaging")]
    public partial class ModuleStaging
    {
        [Key]
        [Column(Order = 0)]
        public Guid ModuleId { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string ModuleName { get; set; }

        [Key]
        [Column(Order = 2)]
        public Guid ManagementPackId { get; set; }

        [Key]
        [Column(Order = 3)]
        public byte ModuleRole { get; set; }

        [Key]
        [Column(Order = 4)]
        public Guid ModuleTypeId { get; set; }

        [Key]
        [Column(Order = 5)]
        public Guid ParentId { get; set; }

        public Guid? TargetTypeId { get; set; }

        [Key]
        [Column(Order = 6)]
        public string ModuleConfiguration { get; set; }

        [Key]
        [Column(Order = 7)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ModuleOrder { get; set; }

        public Guid? RunAs { get; set; }

        public int? InternalOrder { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }
    }
}
