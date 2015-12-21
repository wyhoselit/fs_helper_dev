namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class AzMan_AzRoleAssignment
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public AzMan_AzRoleAssignment()
        {
            AzMan_Role_AppMember = new HashSet<AzMan_Role_AppMember>();
            AzMan_Role_SIDMember = new HashSet<AzMan_Role_SIDMember>();
            AzMan_AzOperation = new HashSet<AzMan_AzOperation>();
            AzMan_AzTask = new HashSet<AzMan_AzTask>();
        }

        public int ID { get; set; }

        public int? AppID { get; set; }

        public int? ScopeID { get; set; }

        public byte ParentType { get; set; }

        [StringLength(64)]
        public string Name { get; set; }

        [StringLength(1024)]
        public string Description { get; set; }

        [Column(TypeName = "ntext")]
        public string ApplicationData { get; set; }

        public Guid? ObjectGuid { get; set; }

        [Column(TypeName = "timestamp")]
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        [MaxLength(8)]
        public byte[] RowUpdateTimeStamp { get; set; }

        [MaxLength(8)]
        public byte[] ChildUpdateTimeStamp { get; set; }

        public virtual AzMan_AzApplication AzMan_AzApplication { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<AzMan_Role_AppMember> AzMan_Role_AppMember { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<AzMan_Role_SIDMember> AzMan_Role_SIDMember { get; set; }

        public virtual AzMan_AzScope AzMan_AzScope { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<AzMan_AzOperation> AzMan_AzOperation { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<AzMan_AzTask> AzMan_AzTask { get; set; }
    }
}
