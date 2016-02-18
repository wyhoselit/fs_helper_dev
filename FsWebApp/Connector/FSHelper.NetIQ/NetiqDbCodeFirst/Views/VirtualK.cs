namespace NetiqDbCodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("VirtualKS")]
    public partial class VirtualK
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public VirtualK()
        {
            KS = new HashSet<K>();
            ObjectTypes = new HashSet<ObjectType>();
        }

        [Key]
        public int VirtualKSID { get; set; }

        [Required]
        [StringLength(256)]
        public string Name { get; set; }

        public int? ParentVKSID { get; set; }

        public int VersID { get; set; }

        public int LangID { get; set; }

        public int Status { get; set; }

        public int Platform { get; set; }

        public int CreateTime { get; set; }

        [Required]
        [MaxLength(85)]
        public byte[] CreateUserID { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }

        public int IconID { get; set; }

        public int ModificationTime { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public int IsKSBAG { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public int IsKSBAGMEMBER { get; set; }

        [Column(TypeName = "timestamp")]
        [MaxLength(8)]
        [Timestamp]
        public byte[] tStamp { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<K> KS { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ObjectType> ObjectTypes { get; set; }
    }
}
