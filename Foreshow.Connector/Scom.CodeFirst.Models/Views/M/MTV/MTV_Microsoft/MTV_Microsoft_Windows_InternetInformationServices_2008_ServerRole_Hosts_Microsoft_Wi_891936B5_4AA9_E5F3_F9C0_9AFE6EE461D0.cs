namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class MTV_Microsoft_Windows_InternetInformationServices_2008_ServerRole_Hosts_Microsoft_Wi_891936B5_4AA9_E5F3_F9C0_9AFE6EE461D0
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
