namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class AzMan_AzApplication
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public AzMan_AzApplication()
        {
            AzMan_AzApplicationGroup = new HashSet<AzMan_AzApplicationGroup>();
            AzMan_AzOperation = new HashSet<AzMan_AzOperation>();
            AzMan_AzScope = new HashSet<AzMan_AzScope>();
            AzMan_AzTask = new HashSet<AzMan_AzTask>();
            AzMan_AzRoleAssignment = new HashSet<AzMan_AzRoleAssignment>();
        }

        public int ID { get; set; }

        public Guid? ObjectGuid { get; set; }

        public int StoreID { get; set; }

        [StringLength(512)]
        public string Name { get; set; }

        [StringLength(1024)]
        public string Description { get; set; }

        [Column(TypeName = "ntext")]
        public string ApplicationData { get; set; }

        public bool? ApplyStoreSacl { get; set; }

        public bool? GenerateAudits { get; set; }

        public int? AuthzInterfaceClsId { get; set; }

        [StringLength(50)]
        public string ApplicationVersion { get; set; }

        [Column(TypeName = "timestamp")]
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        [MaxLength(8)]
        public byte[] RowUpdateTimeStamp { get; set; }

        [MaxLength(8)]
        public byte[] ChildUpdateTimeStamp { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<AzMan_AzApplicationGroup> AzMan_AzApplicationGroup { get; set; }

        public virtual AzMan_AzAuthorizationStore AzMan_AzAuthorizationStore { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<AzMan_AzOperation> AzMan_AzOperation { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<AzMan_AzScope> AzMan_AzScope { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<AzMan_AzTask> AzMan_AzTask { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<AzMan_AzRoleAssignment> AzMan_AzRoleAssignment { get; set; }
    }
}
