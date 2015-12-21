namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("RulesStaging")]
    public partial class RulesStaging
    {
        [Key]
        public Guid RuleId { get; set; }

        [Required]
        [StringLength(256)]
        public string RuleName { get; set; }

        public Guid? ManagementPackId { get; set; }

        public Guid TargetManagedEntityType { get; set; }

        [Required]
        [StringLength(256)]
        public string RuleCategory { get; set; }

        public byte RuleEnabled { get; set; }

        public bool RuleGuaranteedDelivery { get; set; }

        public byte? RulePriority { get; set; }

        public bool? RuleRemotable { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }

        public byte DiscardLevel { get; set; }
    }
}
