namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DeploySequence")]
    public partial class DeploySequence
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public DeploySequence()
        {
            DeployItems = new HashSet<DeployItem>();
        }

        public Guid DeploySequenceId { get; set; }

        [Required]
        [StringLength(128)]
        public string DeploySequenceName { get; set; }

        public Guid PackTransactionId { get; set; }

        [Required]
        [StringLength(255)]
        public string Outcome { get; set; }

        public int StatusId { get; set; }

        public bool ForDelete { get; set; }

        [Column(TypeName = "xml")]
        [Required]
        public string Sequence { get; set; }

        public DateTime Execution { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<DeployItem> DeployItems { get; set; }
    }
}
