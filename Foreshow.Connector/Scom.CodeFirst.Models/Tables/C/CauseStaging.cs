namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("CauseStaging")]
    public partial class CauseStaging
    {
        [Key]
        [Column(Order = 0)]
        public Guid CauseId { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string CauseName { get; set; }

        [Key]
        [Column(Order = 2)]
        public Guid ManagementPackId { get; set; }

        [Key]
        [Column(Order = 3)]
        public Guid TargetManagedEntityType { get; set; }

        [Key]
        [Column(Order = 4)]
        public byte CauseAccessibility { get; set; }

        [Key]
        [Column(Order = 5)]
        public bool CauseActionable { get; set; }

        [Key]
        [Column(Order = 6)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int CauseAprioriProbability { get; set; }
    }
}
