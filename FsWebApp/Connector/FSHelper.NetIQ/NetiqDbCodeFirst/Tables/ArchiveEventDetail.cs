namespace NetiqDbCodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ArchiveEventDetail")]
    public partial class ArchiveEventDetail
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int EventID { get; set; }

        public int? DropKPObjID { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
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
    }
}
