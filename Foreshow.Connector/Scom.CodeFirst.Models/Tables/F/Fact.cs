namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Fact")]
    public partial class Fact
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Fact()
        {
            FactDegenerateDimensions = new HashSet<FactDegenerateDimension>();
            FactDimensions = new HashSet<FactDimension>();
            FactMeasures = new HashSet<FactMeasure>();
            FactRelationships = new HashSet<FactRelationship>();
        }

        public Guid FactId { get; set; }

        [Required]
        [StringLength(256)]
        public string FactName { get; set; }

        public Guid ManagementPackId { get; set; }

        public byte Accessibility { get; set; }

        public byte FactType { get; set; }

        public Guid Domain { get; set; }

        public byte TimeGrain { get; set; }

        public Guid? SourceType { get; set; }

        public Guid? SourceDimension { get; set; }

        public string FactInnerXML { get; set; }

        public Guid? Template { get; set; }

        public DateTime TimeAdded { get; set; }

        public DateTime LastModified { get; set; }

        public virtual ManagementPack ManagementPack { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<FactDegenerateDimension> FactDegenerateDimensions { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<FactDimension> FactDimensions { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<FactMeasure> FactMeasures { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<FactRelationship> FactRelationships { get; set; }
    }
}
