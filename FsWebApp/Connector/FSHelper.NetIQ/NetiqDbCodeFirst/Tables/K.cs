namespace NetiqDbCodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("KS")]
    public partial class K
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public K()
        {
            KS_ObjectType = new HashSet<KS_ObjectType>();
            KSScripts = new HashSet<KSScript>();
            KSStringDefs = new HashSet<KSStringDef>();
            KS1 = new HashSet<K>();
            KS = new HashSet<K>();
        }

        [Key]
        public int KSID { get; set; }

        [Required]
        [StringLength(256)]
        public string Name { get; set; }

        [StringLength(256)]
        public string OriginKSName { get; set; }

        public int? VersID { get; set; }

        public int? LangID { get; set; }

        public int Status { get; set; }

        public int Platform { get; set; }

        public int CreateTime { get; set; }

        [Required]
        [MaxLength(85)]
        public byte[] CreateUserID { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }

        public int ModificationTime { get; set; }

        public int? SourceID { get; set; }

        [StringLength(20)]
        public string BuildID { get; set; }

        public int? VirtualKSID { get; set; }

        [StringLength(255)]
        public string Description { get; set; }

        [StringLength(255)]
        public string Help { get; set; }

        [StringLength(10)]
        public string Delimiter { get; set; }

        [StringLength(10)]
        public string PathDelimiter { get; set; }

        public int? KSDataSourceXMLPt { get; set; }

        public int? KSParameterXMLPt { get; set; }

        public int? KSScheduleXMLPt { get; set; }

        public int? KSActionXMLPt { get; set; }

        public int? KSAdvancedXMLPt { get; set; }

        public int? KSObjListXMLPt { get; set; }

        public int? ReservedInteger1 { get; set; }

        public int? ReservedInteger2 { get; set; }

        [StringLength(255)]
        public string ReservedVarchar { get; set; }

        public int? KSDiscoveryXMLPt { get; set; }

        [Column(TypeName = "timestamp")]
        [MaxLength(8)]
        [Timestamp]
        public byte[] tStamp { get; set; }

        public bool HasSensitiveData { get; set; }

        public int? blobid { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<KS_ObjectType> KS_ObjectType { get; set; }

        public virtual VirtualK VirtualK { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<KSScript> KSScripts { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<KSStringDef> KSStringDefs { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<K> KS1 { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<K> KS { get; set; }
    }
}
