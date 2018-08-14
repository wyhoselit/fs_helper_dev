namespace NetIQ92CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class HealthCheckJobsDownForEachMS
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int MSObjID { get; set; }

        public string JobIDXML { get; set; }

        public int? IsConsolidatedEventRaised { get; set; }

        public int? NoAgentsDown { get; set; }

        public int? TotalAgents { get; set; }

        public int? PercentAgentsDown { get; set; }
    }
}
