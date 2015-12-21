namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Veeam$Virt$Extensions$VMware$VMDSDATA_CENTER")]
    public partial class MT_Veeam_Virt_Extensions_VMware_VMDSDATA_CENTER
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string datacenterName_196A097A_7112_6456_3A91_AF25FC6262CC { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string folderName_2C32CCF8_8FB2_1A73_A411_843BD8225A01 { get; set; }

        [StringLength(256)]
        public string vCenterName_5E17C94F_7DE0_1CB5_195E_002D78EC5D86 { get; set; }

        [Required]
        [StringLength(256)]
        public string id_1D4899AC_B503_97BA_DC1D_B8814860A96D { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
