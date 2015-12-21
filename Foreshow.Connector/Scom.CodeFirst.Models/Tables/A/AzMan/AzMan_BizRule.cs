namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class AzMan_BizRule
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public AzMan_BizRule()
        {
            AzMan_AzApplicationGroup = new HashSet<AzMan_AzApplicationGroup>();
            AzMan_AzTask = new HashSet<AzMan_AzTask>();
        }

        public int ID { get; set; }

        public int ParentId { get; set; }

        public byte ParentType { get; set; }

        [StringLength(512)]
        public string BizRuleImportedPath { get; set; }

        [Column(TypeName = "ntext")]
        public string BizRule { get; set; }

        [StringLength(64)]
        public string BizRuleLanguage { get; set; }

        [Column(TypeName = "timestamp")]
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        [MaxLength(8)]
        public byte[] RowUpdateTimeStamp { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<AzMan_AzApplicationGroup> AzMan_AzApplicationGroup { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<AzMan_AzTask> AzMan_AzTask { get; set; }
    }
}
