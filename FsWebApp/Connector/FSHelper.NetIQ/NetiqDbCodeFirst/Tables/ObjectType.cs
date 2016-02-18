namespace NetiqDbCodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ObjectType")]
    public partial class ObjectType
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public ObjectType()
        {
            KS_ObjectType = new HashSet<KS_ObjectType>();
            Objects = new HashSet<Object>();
            VirtualKS = new HashSet<VirtualK>();
        }

        [Key]
        public int TypeID { get; set; }

        [Required]
        [StringLength(40)]
        public string Name { get; set; }

        public int IconID { get; set; }

        [StringLength(20)]
        public string Header1 { get; set; }

        [StringLength(20)]
        public string Header2 { get; set; }

        [StringLength(20)]
        public string Header3 { get; set; }

        [StringLength(20)]
        public string Header4 { get; set; }

        [StringLength(20)]
        public string Header5 { get; set; }

        [StringLength(20)]
        public string Header6 { get; set; }

        [StringLength(20)]
        public string Header7 { get; set; }

        [StringLength(20)]
        public string Header8 { get; set; }

        public int? ComponentID { get; set; }

        public int? VTypeID { get; set; }

        [Column(TypeName = "timestamp")]
        [MaxLength(8)]
        [Timestamp]
        public byte[] tStamp { get; set; }

        public bool? IsFCO { get; set; }

        public bool? IsDevice { get; set; }

        public virtual Component Component { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<KS_ObjectType> KS_ObjectType { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Object> Objects { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<VirtualK> VirtualKS { get; set; }
    }
}
