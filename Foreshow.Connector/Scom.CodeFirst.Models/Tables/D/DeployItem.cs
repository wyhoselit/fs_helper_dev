namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DeployItem")]
    public partial class DeployItem
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public DeployItem()
        {
            ResourceAssignments = new HashSet<ResourceAssignment>();
            ResourceStoreAssignments = new HashSet<ResourceStoreAssignment>();
        }

        public Guid DeployItemId { get; set; }

        [Required]
        [StringLength(128)]
        public string DeployItemName { get; set; }

        public Guid DeploySequenceId { get; set; }

        public Guid? MPElementId { get; set; }

        [Required]
        [StringLength(255)]
        public string DeployerAssemblyName { get; set; }

        [Required]
        [StringLength(255)]
        public string Outcome { get; set; }

        public int StatusId { get; set; }

        public bool ForDelete { get; set; }

        [Required]
        public byte[] Deployer { get; set; }

        [Column(TypeName = "xml")]
        [Required]
        public string Entity { get; set; }

        public DateTime Execution { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }

        public virtual DeploySequence DeploySequence { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ResourceAssignment> ResourceAssignments { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ResourceStoreAssignment> ResourceStoreAssignments { get; set; }
    }
}
