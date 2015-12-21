namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class AzMan_AzAuthorizationStore
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public AzMan_AzAuthorizationStore()
        {
            AzMan_AzApplication = new HashSet<AzMan_AzApplication>();
            AzMan_AzApplicationGroup = new HashSet<AzMan_AzApplicationGroup>();
        }

        public int ID { get; set; }

        public Guid? ObjectGuid { get; set; }

        [StringLength(1024)]
        public string Description { get; set; }

        [StringLength(512)]
        public string Name { get; set; }

        [Column(TypeName = "ntext")]
        public string ApplicationData { get; set; }

        public int? DomainTimeout { get; set; }

        public int? ScriptEngineTimeout { get; set; }

        public int? MaxScriptEngines { get; set; }

        [StringLength(50)]
        public string TargetMachine { get; set; }

        public bool? ApplyStoreSacl { get; set; }

        public bool? GenerateAudits { get; set; }

        public int? MajorVersion { get; set; }

        public int? MinorVersion { get; set; }

        [Column(TypeName = "timestamp")]
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        [MaxLength(8)]
        public byte[] RowUpdateTimeStamp { get; set; }

        [MaxLength(8)]
        public byte[] ChildUpdateTimeStamp { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<AzMan_AzApplication> AzMan_AzApplication { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<AzMan_AzApplicationGroup> AzMan_AzApplicationGroup { get; set; }
    }
}
