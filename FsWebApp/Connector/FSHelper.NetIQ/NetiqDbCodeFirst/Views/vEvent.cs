namespace NetiqDbCodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("vEvent")]
    public partial class vEvent
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int EventID { get; set; }

        public int? ParentEventID { get; set; }

        public int? JobID { get; set; }

        [StringLength(128)]
        public string ModKSName { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(12)]
        public string Status { get; set; }

        [StringLength(20)]
        public string Severity { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int SeverityOrder { get; set; }

        [Key]
        [Column(Order = 3)]
        public string MachineName { get; set; }

        [StringLength(128)]
        public string ServerName { get; set; }

        [StringLength(128)]
        public string ObjectName { get; set; }

        public DateTime? LastOccurrenceTime { get; set; }

        public DateTime? FirstOccurrenceTime { get; set; }

        public DateTime? LastUTCTime { get; set; }

        public DateTime? FirstUTCTime { get; set; }

        public int? LastOccurrenceSec { get; set; }

        public int? FirstOccurrenceSec { get; set; }

        [StringLength(255)]
        public string ShortEventMessage { get; set; }

        [Column(TypeName = "text")]
        public string LongEventMessage { get; set; }

        public string Comment { get; set; }

        public DateTime? AcknowledgeTime { get; set; }

        [StringLength(255)]
        public string UserAcknowledged { get; set; }

        [StringLength(256)]
        public string RawKSName { get; set; }

        [Key]
        [Column(Order = 4)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int MachineObjID { get; set; }

        [Key]
        [Column(Order = 5)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int RawStatus { get; set; }

        public int? ObjID { get; set; }

        [Key]
        [Column(Order = 6)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int RawSeverity { get; set; }

        public int? ChildComment { get; set; }

        [Key]
        [Column(Order = 7)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Occurrence { get; set; }

        [Key]
        [Column(Order = 8)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int RootSrvObjID { get; set; }

        public int? IconID { get; set; }

        [Key]
        [Column(Order = 9)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ModificationTime { get; set; }

        public byte? QDW_Flag { get; set; }

        [Key]
        [Column(Order = 10)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int LastOccurTime { get; set; }

        public int? DropKPObjID { get; set; }

        [Key]
        [Column(Order = 11)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int FirstOccurTime { get; set; }

        [StringLength(169)]
        public string TypeObjName { get; set; }

        public int? AckTime { get; set; }

        [MaxLength(85)]
        public byte[] AckUserID { get; set; }
    }
}
