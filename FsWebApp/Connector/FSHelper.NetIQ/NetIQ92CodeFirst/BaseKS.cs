namespace NetIQ92CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class BaseKS
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public BaseKS()
        {
            BaseKS_ObjectType = new HashSet<BaseKS_ObjectType>();
        }

        [Key]
        public int KSID { get; set; }

        [Required]
        [StringLength(256)]
        public string Name { get; set; }

        public int? VersID { get; set; }

        public int? LanguageID { get; set; }

        public int? KSStatus { get; set; }

        public int? IconID { get; set; }

        public int? PlatformID { get; set; }

        public int? SourceID { get; set; }

        [StringLength(128)]
        public string BaseKSName { get; set; }

        [StringLength(128)]
        public string KSGName { get; set; }

        [StringLength(20)]
        public string BuildID { get; set; }

        [StringLength(10)]
        public string Delimiter { get; set; }

        [StringLength(10)]
        public string PathDelimiter { get; set; }

        [StringLength(256)]
        public string Comment { get; set; }

        [StringLength(256)]
        public string KSDescription { get; set; }

        [StringLength(256)]
        public string Help { get; set; }

        public string ScriptText { get; set; }

        public string DataSourceXML { get; set; }

        public string ParameterXML { get; set; }

        public string ScheduleXML { get; set; }

        public string ActionXML { get; set; }

        public string AdvancedXML { get; set; }

        public string ObjListXML { get; set; }

        public string DiscoveryXML { get; set; }

        public bool? HasSecuredData { get; set; }

        public bool? IsKSG { get; set; }

        public bool? IsBaseKS { get; set; }

        public bool? IsKSGMember { get; set; }

        public bool? PropagateToKS { get; set; }

        public bool? PropagateToJob { get; set; }

        public bool? SyncKS { get; set; }

        [StringLength(128)]
        public string CreateUser { get; set; }

        public int? CreateTime { get; set; }

        public int? BlobID { get; set; }

        public int? ModificationTime { get; set; }

        public int? KSChecksum { get; set; }

        [Column(TypeName = "timestamp")]
        [MaxLength(8)]
        [Timestamp]
        public byte[] tStamp { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<BaseKS_ObjectType> BaseKS_ObjectType { get; set; }
    }
}
