namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DomainTable")]
    public partial class DomainTable
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public DomainTable()
        {
            DomainTableIndexes = new HashSet<DomainTableIndex>();
        }

        [Key]
        public int DomainTableRowId { get; set; }

        public int TableObjectId { get; set; }

        [Required]
        [StringLength(256)]
        public string TableName { get; set; }

        public Guid? DatasetId { get; set; }

        public DateTime CreatedDateTime { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<DomainTableIndex> DomainTableIndexes { get; set; }
    }
}
