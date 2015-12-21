namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$SystemCenter$AgentManager")]
    public partial class MT_Microsoft_SystemCenter_AgentManager
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        public DateTime? TaskStartTime_CBE9B0DE_79B7_9BA8_1BB8_06DB26A45705 { get; set; }

        public DateTime? TaskEndTime_F2DD5853_7606_2348_9487_02C2F0AD658C { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
