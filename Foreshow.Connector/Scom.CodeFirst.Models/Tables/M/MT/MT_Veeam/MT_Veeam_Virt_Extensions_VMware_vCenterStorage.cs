namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Veeam$Virt$Extensions$VMware$vCenterStorage")]
    public partial class MT_Veeam_Virt_Extensions_VMware_vCenterStorage
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string version_66E8FF28_AF6D_56AA_0C6D_BE1C0897B132 { get; set; }

        [StringLength(256)]
        public string vCenterName_046426A3_E983_EE90_A57C_6981A06DDD42 { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [Required]
        [StringLength(256)]
        public string id_FB4277F5_022A_BEA4_BBF3_63DDCD025779 { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
