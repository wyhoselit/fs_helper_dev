namespace NetIQ92CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Event")]
    public partial class Event
    {
        public int EventID { get; set; }

        public int? ParentEventID { get; set; }

        public int? JobID { get; set; }

        public int MachineObjID { get; set; }

        [Required]
        [StringLength(128)]
        public string MachineName { get; set; }

        public int Status { get; set; }

        public int LastOccurTime { get; set; }

        public int? ObjID { get; set; }

        [StringLength(256)]
        public string KPName { get; set; }

        public int Severity { get; set; }

        [StringLength(255)]
        public string EventMsg { get; set; }

        public int Occurrence { get; set; }

        public int? IconID { get; set; }

        public int ModificationTime { get; set; }

        public int? ChildComment { get; set; }

        public int RootSrvObjID { get; set; }

        public double? Value { get; set; }

        public int? DepJobID { get; set; }

        [StringLength(255)]
        public string ElementID { get; set; }

        [Column(TypeName = "timestamp")]
        [MaxLength(8)]
        [Timestamp]
        public byte[] tStamp { get; set; }

        public int? UserEventID { get; set; }

        public virtual EventDetail EventDetail { get; set; }

        public virtual EventTransition EventTransition { get; set; }
    }
}
