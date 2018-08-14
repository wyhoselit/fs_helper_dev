namespace NetIQ92CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class CC_FetchTrace_Event
    {
        [Key]
        public DateTime Time { get; set; }

        [Required]
        [StringLength(256)]
        public string SP_Name { get; set; }

        public int Spot { get; set; }

        [Required]
        [StringLength(1)]
        public string Status { get; set; }

        public int? LocalMGID { get; set; }

        public int? MGServerRepopulationNeeded { get; set; }

        public int? LastRetrievalTime_Event { get; set; }

        public int? FullRetrievalRequired_Event { get; set; }

        public int? MyLastVSGModRefreshTime_Event { get; set; }

        public int? MAX_ModificationTime_Event { get; set; }

        public int? Additiontime_Server { get; set; }

        public int? Retrievalmode { get; set; }
    }
}
