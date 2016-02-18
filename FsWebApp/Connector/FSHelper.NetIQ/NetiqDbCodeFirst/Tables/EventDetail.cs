namespace NetiqDbCodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("EventDetail")]
    public partial class EventDetail
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public EventDetail()
        {
            EventDetailActions = new HashSet<EventDetailAction>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int EventID { get; set; }

        public int? DropKPObjID { get; set; }

        public int FirstOccurTime { get; set; }

        public int? UserStatusID { get; set; }

        [StringLength(169)]
        public string TypeObjName { get; set; }

        public string Comment { get; set; }

        [StringLength(255)]
        public string AgentMsgshort { get; set; }

        [Column(TypeName = "text")]
        public string AgentMsglong { get; set; }

        public int? AckTime { get; set; }

        [MaxLength(85)]
        public byte[] AckUserID { get; set; }

        public int? AJobID { get; set; }

        [StringLength(255)]
        public string ActionIdxString { get; set; }

        public int? ReservedInteger1 { get; set; }

        public int? ReservedInteger2 { get; set; }

        [StringLength(255)]
        public string ReservedVarchar1 { get; set; }

        [Column(TypeName = "timestamp")]
        [MaxLength(8)]
        [Timestamp]
        public byte[] tStamp { get; set; }

        public virtual Event Event { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<EventDetailAction> EventDetailActions { get; set; }
    }
}
