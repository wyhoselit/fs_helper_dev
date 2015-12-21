namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DeployedResource")]
    public partial class DeployedResource
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public DeployedResource()
        {
            ResourceAssignments = new HashSet<ResourceAssignment>();
        }

        [Key]
        public Guid ResourceId { get; set; }

        [Required]
        [StringLength(128)]
        public string ResourceName { get; set; }

        public Guid PackTransactionId { get; set; }

        [StringLength(256)]
        public string FileName { get; set; }

        [StringLength(256)]
        public string ResourceCategory { get; set; }

        public byte[] ResourceValue { get; set; }

        public DateTime? FileCreationDate { get; set; }

        public DateTime? FileModifiedDate { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ResourceAssignment> ResourceAssignments { get; set; }
    }
}
