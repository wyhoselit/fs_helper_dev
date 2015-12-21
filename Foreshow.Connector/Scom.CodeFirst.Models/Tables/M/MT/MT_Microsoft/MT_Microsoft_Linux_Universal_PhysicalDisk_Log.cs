namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Microsoft$Linux$Universal$PhysicalDisk_Log")]
    public partial class MT_Microsoft_Linux_Universal_PhysicalDisk_Log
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

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_InterfaceType_FB347658_03CC_473A_1CD2_6529443AB3E9 { get; set; }

        [StringLength(256)]
        public string Post_InterfaceType_FB347658_03CC_473A_1CD2_6529443AB3E9 { get; set; }

        [StringLength(256)]
        public string Pre_Size_DBFE9815_14B8_D18A_FABF_D5FD3E92485B { get; set; }

        [StringLength(256)]
        public string Post_Size_DBFE9815_14B8_D18A_FABF_D5FD3E92485B { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string Pre_Model_13AF565A_51FD_F411_796A_7E32FCF31D58 { get; set; }

        [StringLength(256)]
        public string Post_Model_13AF565A_51FD_F411_796A_7E32FCF31D58 { get; set; }

        [StringLength(256)]
        public string Pre_TotalSectors_9B2AF2C2_9467_1A6C_3A73_CE3FAACB1AAF { get; set; }

        [StringLength(256)]
        public string Post_TotalSectors_9B2AF2C2_9467_1A6C_3A73_CE3FAACB1AAF { get; set; }

        [StringLength(256)]
        public string Pre_TotalCylinders_D1FEF736_7B26_E117_797C_39C984C5571E { get; set; }

        [StringLength(256)]
        public string Post_TotalCylinders_D1FEF736_7B26_E117_797C_39C984C5571E { get; set; }

        [StringLength(256)]
        public string Pre_TotalHeads_572F94C3_D9B7_3114_A8E0_1DFA7B22B888 { get; set; }

        [StringLength(256)]
        public string Post_TotalHeads_572F94C3_D9B7_3114_A8E0_1DFA7B22B888 { get; set; }

        [StringLength(256)]
        public string Pre_DeviceName_34EB60B2_DD0A_324B_BD91_0E674E2C5C6B { get; set; }

        [StringLength(256)]
        public string Post_DeviceName_34EB60B2_DD0A_324B_BD91_0E674E2C5C6B { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
