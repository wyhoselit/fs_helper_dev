namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class AzMan_AzApplicationGroup
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public AzMan_AzApplicationGroup()
        {
            AzMan_Group_AppMember = new HashSet<AzMan_Group_AppMember>();
            AzMan_Group_SIDMember = new HashSet<AzMan_Group_SIDMember>();
            AzMan_LDAPQuery = new HashSet<AzMan_LDAPQuery>();
            AzMan_BizRule = new HashSet<AzMan_BizRule>();
        }

        public int ID { get; set; }

        public Guid? ObjectGuid { get; set; }

        public int? StoreID { get; set; }

        public int? AppID { get; set; }

        public int? ScopeID { get; set; }

        public byte ParentType { get; set; }

        [StringLength(64)]
        public string Name { get; set; }

        [StringLength(1024)]
        public string Description { get; set; }

        [Column(TypeName = "ntext")]
        public string ApplicationData { get; set; }

        public byte? GroupType { get; set; }

        public int? LdapQueryID { get; set; }

        [Column(TypeName = "timestamp")]
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        [MaxLength(8)]
        public byte[] RowUpdateTimeStamp { get; set; }

        [MaxLength(8)]
        public byte[] ChildUpdateTimeStamp { get; set; }

        public virtual AzMan_AzApplication AzMan_AzApplication { get; set; }

        public virtual AzMan_AzAuthorizationStore AzMan_AzAuthorizationStore { get; set; }

        public virtual AzMan_AzScope AzMan_AzScope { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<AzMan_Group_AppMember> AzMan_Group_AppMember { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<AzMan_Group_SIDMember> AzMan_Group_SIDMember { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<AzMan_LDAPQuery> AzMan_LDAPQuery { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<AzMan_BizRule> AzMan_BizRule { get; set; }
    }
}
