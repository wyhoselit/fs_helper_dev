namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("UIPageSet")]
    public partial class UIPageSet
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public UIPageSet()
        {
            UIPageReferences = new HashSet<UIPageReference>();
        }

        public Guid UIPageSetId { get; set; }

        [Required]
        [StringLength(256)]
        public string UIPageSetName { get; set; }

        public Guid ManagementPackId { get; set; }

        public Guid UIPageSetTypeDefinitionId { get; set; }

        public string UIPageSetOutputTransform { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }

        public virtual ManagementPack ManagementPack { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<UIPageReference> UIPageReferences { get; set; }
    }
}
