namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("RuleModule")]
    public partial class RuleModule
    {
        [Key]
        [Column(Order = 0)]
        public Guid RuleModuleId { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string RuleModuleName { get; set; }

        [Key]
        [Column(Order = 2)]
        public byte RuleModuleRole { get; set; }

        [Key]
        [Column(Order = 3)]
        public Guid ModuleTypeId { get; set; }

        [Key]
        [Column(Order = 4)]
        public Guid RuleId { get; set; }

        public Guid? TargetTypeId { get; set; }

        [Key]
        [Column(Order = 5)]
        public string RuleModuleConfiguration { get; set; }

        [Key]
        [Column(Order = 6)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int RuleModuleOrder { get; set; }
    }
}
