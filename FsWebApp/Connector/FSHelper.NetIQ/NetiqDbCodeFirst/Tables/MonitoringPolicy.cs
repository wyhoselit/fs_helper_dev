namespace NetiqDbCodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MonitoringPolicy")]
    public partial class MonitoringPolicy
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public MonitoringPolicy()
        {
            CC_MPCCMPMapping = new HashSet<CC_MPCCMPMapping>();
        }

        public int MonitoringPolicyID { get; set; }

        public int ViewID { get; set; }

        public int ObjID { get; set; }

        public int VirtualKSID { get; set; }

        public int ModificationTime { get; set; }

        public int VHModificationTime { get; set; }

        public int KSModificationTime { get; set; }

        public int? NumberOfRetry { get; set; }

        [Required]
        [MaxLength(85)]
        public byte[] CreateUserID { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CC_MPCCMPMapping> CC_MPCCMPMapping { get; set; }
    }
}
