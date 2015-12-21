namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$Linux$Universal$DiskPartition_Log")]
    public partial class MT_Microsoft_Linux_Universal_DiskPartition_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_DeviceID_76FE57D8_F808_15E1_EDC0_E929FBA69DEF { get; set; }

        [StringLength(256)]
        public string Post_DeviceID_76FE57D8_F808_15E1_EDC0_E929FBA69DEF { get; set; }

        [StringLength(256)]
        public string Pre_BlockSize_0B6754ED_BC1D_9BD6_27E8_DEC8ECEE4739 { get; set; }

        [StringLength(256)]
        public string Post_BlockSize_0B6754ED_BC1D_9BD6_27E8_DEC8ECEE4739 { get; set; }

        [StringLength(256)]
        public string Pre_PrimaryPartition_856B990E_0B3E_33BB_52B9_2B1CCB9CB107 { get; set; }

        [StringLength(256)]
        public string Post_PrimaryPartition_856B990E_0B3E_33BB_52B9_2B1CCB9CB107 { get; set; }

        [StringLength(256)]
        public string Pre_Size_6E31E38D_B68E_ABA0_270A_3E2D83B6C33C { get; set; }

        [StringLength(256)]
        public string Post_Size_6E31E38D_B68E_ABA0_270A_3E2D83B6C33C { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_Bootable_DE2FDA35_C9B9_C4B8_B72A_29E2297A3636 { get; set; }

        [StringLength(256)]
        public string Post_Bootable_DE2FDA35_C9B9_C4B8_B72A_29E2297A3636 { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(256)]
        public string Pre_DiskIndex_A0A481AD_CE52_3E98_499A_1C846AC4C51B { get; set; }

        [StringLength(256)]
        public string Post_DiskIndex_A0A481AD_CE52_3E98_499A_1C846AC4C51B { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string Pre_DeviceName_34EB60B2_DD0A_324B_BD91_0E674E2C5C6B { get; set; }

        [StringLength(256)]
        public string Post_DeviceName_34EB60B2_DD0A_324B_BD91_0E674E2C5C6B { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
