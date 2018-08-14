namespace NetIQ92CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("AMHeartbeat")]
    public partial class AMHeartbeat
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ObjID { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int JobID { get; set; }

        public int? DownInterval { get; set; }

        public DateTime? LastEventReceivedTime { get; set; }

        public DateTime? LastDataReceivedTime { get; set; }

        public int? IsDown { get; set; }

        public int? IsDownNew { get; set; }

        public DateTime? StatusChangedTime { get; set; }

        public int? AgentDownSeverity { get; set; }

        public int? AgentUpSeverity { get; set; }

        [StringLength(1)]
        public string GenerateEvent { get; set; }

        [StringLength(1)]
        public string GenerateData { get; set; }

        [StringLength(1)]
        public string GenerateUpEvent { get; set; }

        [StringLength(1)]
        public string NeedICMPping { get; set; }

        [StringLength(1)]
        public string PerformTracert { get; set; }

        [StringLength(1)]
        public string ConnectMCPort { get; set; }

        [StringLength(1)]
        public string ProbeviaRPC { get; set; }

        [StringLength(1)]
        public string TestRegistry { get; set; }

        [StringLength(1)]
        public string CheckAgentStatus { get; set; }

        public int? InvestigatingMSObjID { get; set; }
    }
}
