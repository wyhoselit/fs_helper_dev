namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DeploySequenceStaging")]
    public partial class DeploySequenceStaging
    {
        [Key]
        [Column(Order = 0)]
        public Guid DeploySequenceId { get; set; }

        [Key]
        [Column(Order = 1)]
        public string DeploySequenceName { get; set; }

        [Key]
        [Column(Order = 2)]
        public Guid PackTransactionId { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(255)]
        public string Outcome { get; set; }

        [Key]
        [Column(Order = 4)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int StatusId { get; set; }

        [Key]
        [Column(Order = 5)]
        public bool ForDelete { get; set; }

        [Key]
        [Column(Order = 6, TypeName = "xml")]
        public string Sequence { get; set; }

        public DateTime? Execution { get; set; }
    }
}
