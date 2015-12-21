namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class AzMan_AzTask
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public AzMan_AzTask()
        {
            AzMan_Task_To_Task_Link = new HashSet<AzMan_Task_To_Task_Link>();
            AzMan_BizRule = new HashSet<AzMan_BizRule>();
            AzMan_AzRoleAssignment = new HashSet<AzMan_AzRoleAssignment>();
            AzMan_AzOperation = new HashSet<AzMan_AzOperation>();
        }

        public int ID { get; set; }

        public Guid? ObjectGuid { get; set; }

        public int? AppID { get; set; }

        public int? ScopeID { get; set; }

        public byte ParentType { get; set; }

        [StringLength(64)]
        public string Name { get; set; }

        [StringLength(1024)]
        public string Description { get; set; }

        [Column(TypeName = "ntext")]
        public string ApplicationData { get; set; }

        public bool? IsRoleDefinition { get; set; }

        [Column(TypeName = "timestamp")]
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        [MaxLength(8)]
        public byte[] RowUpdateTimeStamp { get; set; }

        [MaxLength(8)]
        public byte[] ChildUpdateTimeStamp { get; set; }

        public virtual AzMan_AzApplication AzMan_AzApplication { get; set; }

        public virtual AzMan_AzScope AzMan_AzScope { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<AzMan_Task_To_Task_Link> AzMan_Task_To_Task_Link { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<AzMan_BizRule> AzMan_BizRule { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<AzMan_AzRoleAssignment> AzMan_AzRoleAssignment { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<AzMan_AzOperation> AzMan_AzOperation { get; set; }
    }
}
