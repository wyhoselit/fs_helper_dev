namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DeployedManifest")]
    public partial class DeployedManifest
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public DeployedManifest()
        {
            DeployedReferences = new HashSet<DeployedReference>();
        }

        [Key]
        public Guid PackTransactionId { get; set; }

        [Column(TypeName = "xml")]
        [Required]
        public string PackManifest { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastNodified { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<DeployedReference> DeployedReferences { get; set; }
    }
}
