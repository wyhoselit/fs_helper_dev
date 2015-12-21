namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class AzMan_AzScope
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public AzMan_AzScope()
        {
            AzMan_AzApplicationGroup = new HashSet<AzMan_AzApplicationGroup>();
            AzMan_AzRoleAssignment = new HashSet<AzMan_AzRoleAssignment>();
            AzMan_AzTask = new HashSet<AzMan_AzTask>();
        }

        public int ID { get; set; }

        public int AppID { get; set; }

        [Column(TypeName = "ntext")]
        public string Name { get; set; }

        public int NameLen { get; set; }

        [MaxLength(32)]
        public byte[] NameHash { get; set; }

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

        public bool? HasSpecificUsers { get; set; }

        public virtual AzMan_AzApplication AzMan_AzApplication { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<AzMan_AzApplicationGroup> AzMan_AzApplicationGroup { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<AzMan_AzRoleAssignment> AzMan_AzRoleAssignment { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<AzMan_AzTask> AzMan_AzTask { get; set; }
    }
}
