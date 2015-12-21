namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("CausalityRule")]
    public partial class CausalityRule
    {
        [Key]
        [Column(Order = 0)]
        public Guid CausalityRuleId { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string CausalityRuleName { get; set; }

        [Key]
        [Column(Order = 2)]
        public Guid SymptomId { get; set; }

        [Key]
        [Column(Order = 3)]
        public Guid ManagementPackId { get; set; }

        [Key]
        [Column(Order = 4)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int CausalProbability { get; set; }

        [Key]
        [Column(Order = 5)]
        public Guid CausedBy { get; set; }

        [Key]
        [Column(Order = 6)]
        public DateTime TimeAdded { get; set; }

        [Key]
        [Column(Order = 7)]
        public DateTime LastModified { get; set; }

        public virtual ManagementPack ManagementPack { get; set; }
    }
}
