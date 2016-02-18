namespace NetiqDbCodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Job")]
    public partial class Job
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Job()
        {
            ActionTmpls = new HashSet<ActionTmpl>();
            EventTransitions = new HashSet<EventTransition>();
            JobObjects = new HashSet<JobObject>();
            ParentJobProperties = new HashSet<ParentJobProperty>();
        }

        public int JobID { get; set; }

        [Required]
        [StringLength(256)]
        public string KSName { get; set; }

        public int? ParentJobID { get; set; }

        public int? VirtualJobID { get; set; }

        public int VersID { get; set; }

        public int LangID { get; set; }

        public int? OrigViewID { get; set; }

        public int? Status { get; set; }

        public int? MachineObjID { get; set; }

        public int? DropKPObjID { get; set; }

        [MaxLength(85)]
        public byte[] SubmitUserID { get; set; }

        public int? SubmitTime { get; set; }

        [MaxLength(85)]
        public byte[] StopUserID { get; set; }

        public int? StopTime { get; set; }

        [MaxLength(85)]
        public byte[] PauseUserID { get; set; }

        public int? PauseTime { get; set; }

        [MaxLength(85)]
        public byte[] RestartUserID { get; set; }

        public int? RestartTime { get; set; }

        public int? MCPauseTime { get; set; }

        public int? LastRunTime { get; set; }

        public int? ModificationTime { get; set; }

        public int ChildCount { get; set; }

        public int ChildRunningCount { get; set; }

        public int ChildOpenCount { get; set; }

        public int ChildStopCount { get; set; }

        public int ChildErrorCount { get; set; }

        public int? IconID { get; set; }

        public int? SourceID { get; set; }

        [StringLength(20)]
        public string BuildID { get; set; }

        public int? PropID { get; set; }

        public byte? QDW_Flag { get; set; }

        public int? ReservedInteger1 { get; set; }

        public int? ReservedInteger2 { get; set; }

        [StringLength(255)]
        public string ReservedVarchar1 { get; set; }

        public int? MasterJobID { get; set; }

        public bool IsMasterJob { get; set; }

        public int? NodeID { get; set; }

        [StringLength(256)]
        public string DisplayAs { get; set; }

        [Column(TypeName = "timestamp")]
        [MaxLength(8)]
        [Timestamp]
        public byte[] tStamp { get; set; }

        public bool HasSensitiveData { get; set; }

        public int? blobid { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ActionTmpl> ActionTmpls { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<EventTransition> EventTransitions { get; set; }

        public virtual Prop Prop { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<JobObject> JobObjects { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ParentJobProperty> ParentJobProperties { get; set; }
    }
}
