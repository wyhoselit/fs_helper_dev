namespace NetiqDbCodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("HealthCheckJobsDownForEachMS")]
    public partial class HealthCheckJobsDownForEachM
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int MSObjID { get; set; }

        public string JobIDXML { get; set; }

        public int? IsConsolidatedEventRaised { get; set; }
    }
}
