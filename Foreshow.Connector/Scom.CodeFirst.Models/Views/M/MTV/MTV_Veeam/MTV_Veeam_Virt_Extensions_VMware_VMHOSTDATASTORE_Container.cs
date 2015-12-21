namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Veeam$Virt$Extensions$VMware$VMHOSTDATASTORE$Container")]
    public partial class MTV_Veeam_Virt_Extensions_VMware_VMHOSTDATASTORE_Container
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string id_A4BBE569_2FB6_C669_5468_2961C39D065C { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(256)]
        public string nworksCollector_F4B28C06_D888_5DE6_C9E3_266149FC664A { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }
    }
}
