namespace NetiqDbCodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class CC_ManagementGroup
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public CC_ManagementGroup()
        {
            CC_CMMGLastRetrievalTime_Event = new HashSet<CC_CMMGLastRetrievalTime_Event>();
            CC_CMMGLastRetrievalTime_Job = new HashSet<CC_CMMGLastRetrievalTime_Job>();
            CC_CMMGLastRetrievalTime_ObjType = new HashSet<CC_CMMGLastRetrievalTime_ObjType>();
            CC_CMMGLastRetrievalTime_Server = new HashSet<CC_CMMGLastRetrievalTime_Server>();
            CC_MGMember = new HashSet<CC_MGMember>();
            CC_MGServer = new HashSet<CC_MGServer>();
            CC_MonitoringPolicy = new HashSet<CC_MonitoringPolicy>();
            CC_OCDeletedMGMember = new HashSet<CC_OCDeletedMGMember>();
        }

        [Key]
        public int LocalMGID { get; set; }

        public Guid MGGUID { get; set; }

        [StringLength(255)]
        public string MGName { get; set; }

        public int EventFilterType { get; set; }

        public int JobFilterType { get; set; }

        public int MGServerRepopulationNeeded { get; set; }

        public int? ModificationTime { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CC_CMMGLastRetrievalTime_Event> CC_CMMGLastRetrievalTime_Event { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CC_CMMGLastRetrievalTime_Job> CC_CMMGLastRetrievalTime_Job { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CC_CMMGLastRetrievalTime_ObjType> CC_CMMGLastRetrievalTime_ObjType { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CC_CMMGLastRetrievalTime_Server> CC_CMMGLastRetrievalTime_Server { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CC_MGMember> CC_MGMember { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CC_MGServer> CC_MGServer { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CC_MonitoringPolicy> CC_MonitoringPolicy { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CC_OCDeletedMGMember> CC_OCDeletedMGMember { get; set; }
    }
}
