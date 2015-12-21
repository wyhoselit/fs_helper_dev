namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ViewType")]
    public partial class ViewType
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public ViewType()
        {
            SavedSearches = new HashSet<SavedSearch>();
            ViewTypeSchemaReferences = new HashSet<ViewTypeSchemaReference>();
        }

        public Guid ViewTypeId { get; set; }

        public Guid ManagementPackId { get; set; }

        [Required]
        [StringLength(256)]
        public string ViewTypeName { get; set; }

        public byte ViewTypeAccessibility { get; set; }

        public Guid AssemblyName { get; set; }

        [StringLength(400)]
        public string AssemblyPath { get; set; }

        public string ConfigurationXSD { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }

        public virtual ManagementPack ManagementPack { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<SavedSearch> SavedSearches { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ViewTypeSchemaReference> ViewTypeSchemaReferences { get; set; }
    }
}
