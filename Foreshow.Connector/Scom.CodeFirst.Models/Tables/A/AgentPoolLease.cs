namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("AgentPoolLease")]
    public partial class AgentPoolLease
    {
        [Key]
        public int AgentPoolLeaseRowId { get; set; }

        public Guid AgentPoolId { get; set; }

        public long AgentPoolVersion { get; set; }

        public Guid ProcessId { get; set; }

        public long ProcessVersion { get; set; }

        public long ProcessCounter { get; set; }

        public DateTime LeaseExpirationDateTimeUtc { get; set; }
    }
}
