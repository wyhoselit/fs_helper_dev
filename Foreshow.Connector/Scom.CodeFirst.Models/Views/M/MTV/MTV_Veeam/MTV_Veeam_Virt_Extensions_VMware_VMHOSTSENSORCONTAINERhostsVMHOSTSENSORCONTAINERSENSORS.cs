namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Veeam$Virt$Extensions$VMware$VMHOSTSENSORCONTAINERhostsVMHOSTSENSORCONTAINERSENSORS")]
    public partial class MTV_Veeam_Virt_Extensions_VMware_VMHOSTSENSORCONTAINERhostsVMHOSTSENSORCONTAINERSENSORS
    {
        [Key]
        [Column(Order = 0)]
        public Guid RelationshipId { get; set; }

        [Key]
        [Column(Order = 1)]
        public Guid SourceTypeId { get; set; }

        [Key]
        [Column(Order = 2)]
        public Guid TargetTypeId { get; set; }
    }
}
