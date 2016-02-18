namespace NetiqDbCodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("PortalMasterEventSummary")]
    public partial class PortalMasterEventSummary
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int RootSrvObjID { get; set; }

        public int? MachineObjID { get; set; }

        public int? TotOpenEvent { get; set; }

        public int? TotAckedEvent { get; set; }

        public int? TotClosedEvent { get; set; }

        public int? TotTot { get; set; }
    }
}
