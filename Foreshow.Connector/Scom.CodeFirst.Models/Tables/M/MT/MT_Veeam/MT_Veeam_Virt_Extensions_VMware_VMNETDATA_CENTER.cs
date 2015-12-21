namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Veeam$Virt$Extensions$VMware$VMNETDATA_CENTER")]
    public partial class MT_Veeam_Virt_Extensions_VMware_VMNETDATA_CENTER
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string vCenterName_0AD70B8F_C510_586C_38EC_D24A1B9CAC24 { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [Required]
        [StringLength(256)]
        public string id_5CBE98CB_C097_B1F5_9A00_0FE290D0A354 { get; set; }

        [StringLength(256)]
        public string datacenterName_637D6228_E935_C036_2FC7_280113FEDAA6 { get; set; }

        [StringLength(256)]
        public string folderName_716D4FB2_8852_BF30_8D72_87DD86DCD311 { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
