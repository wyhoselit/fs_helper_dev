namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class MTV_Microsoft_Windows_InternetInformationServices_2000_NNTPServer_Hosts_Microsoft_Wi_5EBBB10C_1AA5_D61B_BB39_A45981773E29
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
