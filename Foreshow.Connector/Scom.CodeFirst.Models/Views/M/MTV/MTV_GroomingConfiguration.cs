namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class MTV_GroomingConfiguration
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int BatchSize { get; set; }

        [Key]
        [Column(Order = 2)]
        public Guid Category { get; set; }

        public string Criteria { get; set; }

        [Key]
        [Column(Order = 3)]
        public bool IsInternal { get; set; }

        [Key]
        [Column(Order = 4)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int RetentionPeriodInMinutes { get; set; }

        [Key]
        [Column(Order = 5)]
        [StringLength(256)]
        public string StoredProcedure { get; set; }

        [Key]
        [Column(Order = 6)]
        public Guid TargetId { get; set; }
    }
}
