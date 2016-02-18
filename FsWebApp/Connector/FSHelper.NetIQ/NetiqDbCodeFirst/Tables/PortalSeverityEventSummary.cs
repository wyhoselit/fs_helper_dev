namespace NetiqDbCodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("PortalSeverityEventSummary")]
    public partial class PortalSeverityEventSummary
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int RootSrvObjID { get; set; }

        public int? SeverityLevel { get; set; }

        public int? SeverityCount { get; set; }
    }
}
