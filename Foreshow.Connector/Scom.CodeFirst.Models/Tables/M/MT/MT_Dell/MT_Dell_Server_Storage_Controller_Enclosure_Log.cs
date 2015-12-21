namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Dell$Server$Storage$Controller$Enclosure_Log")]
    public partial class MT_Dell_Server_Storage_Controller_Enclosure_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_AssetTag_933780E8_0876_9303_D583_A35ABFAA1A9F { get; set; }

        [StringLength(256)]
        public string Post_AssetTag_933780E8_0876_9303_D583_A35ABFAA1A9F { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_EnclosurePartNum_CE86E02A_8DDC_E3CB_8F85_865D40179BF5 { get; set; }

        [StringLength(256)]
        public string Post_EnclosurePartNum_CE86E02A_8DDC_E3CB_8F85_865D40179BF5 { get; set; }

        [StringLength(256)]
        public string Pre_SplitbusPartNum_7ED06508_0AFC_CB1C_B776_68375E2519B2 { get; set; }

        [StringLength(256)]
        public string Post_SplitbusPartNum_7ED06508_0AFC_CB1C_B776_68375E2519B2 { get; set; }

        [StringLength(256)]
        public string Pre_Connector_B8D28D9E_98C2_3BF6_9D2F_15511F01E87B { get; set; }

        [StringLength(256)]
        public string Post_Connector_B8D28D9E_98C2_3BF6_9D2F_15511F01E87B { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_BackplanePartNum_7E7E784C_ADA8_06DA_E601_4419A7136D2E { get; set; }

        [StringLength(256)]
        public string Post_BackplanePartNum_7E7E784C_ADA8_06DA_E601_4419A7136D2E { get; set; }

        [StringLength(256)]
        public string Pre_TargetID_FFB9BBB2_CAA8_906E_F7FC_0A54F5095F34 { get; set; }

        [StringLength(256)]
        public string Post_TargetID_FFB9BBB2_CAA8_906E_F7FC_0A54F5095F34 { get; set; }

        [StringLength(256)]
        public string Pre_ServiceTag_88B61F89_E91F_F4E7_5DD7_05F2E40B1E44 { get; set; }

        [StringLength(256)]
        public string Post_ServiceTag_88B61F89_E91F_F4E7_5DD7_05F2E40B1E44 { get; set; }

        [StringLength(256)]
        public string Pre_SASAddress_F4FA7E28_4A63_D5DE_0481_433C2F451C4F { get; set; }

        [StringLength(256)]
        public string Post_SASAddress_F4FA7E28_4A63_D5DE_0481_433C2F451C4F { get; set; }

        [StringLength(256)]
        public string Pre_Configuration_7A4C9AD5_5D8E_9FFC_2A06_B87DB4492B77 { get; set; }

        [StringLength(256)]
        public string Post_Configuration_7A4C9AD5_5D8E_9FFC_2A06_B87DB4492B77 { get; set; }

        [StringLength(256)]
        public string Pre_WiredOrder_62D520E1_EB25_5D39_DDC7_0B800A2A171D { get; set; }

        [StringLength(256)]
        public string Post_WiredOrder_62D520E1_EB25_5D39_DDC7_0B800A2A171D { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string Pre_AssetName_A599F4E4_2BC1_FF13_351E_828CAFB50A33 { get; set; }

        [StringLength(256)]
        public string Post_AssetName_A599F4E4_2BC1_FF13_351E_828CAFB50A33 { get; set; }

        [StringLength(256)]
        public string Pre_ID_2921787B_6112_9292_A554_4943965E9635 { get; set; }

        [StringLength(256)]
        public string Post_ID_2921787B_6112_9292_A554_4943965E9635 { get; set; }

        [StringLength(256)]
        public string Pre_ProductName_9D39E541_712D_69B2_9E03_2B9ED5D55BFD { get; set; }

        [StringLength(256)]
        public string Post_ProductName_9D39E541_712D_69B2_9E03_2B9ED5D55BFD { get; set; }

        [StringLength(256)]
        public string Pre_FirmwareVersion_2AF306E4_E2CA_3E7E_8C5C_0F16A190CF24 { get; set; }

        [StringLength(256)]
        public string Post_FirmwareVersion_2AF306E4_E2CA_3E7E_8C5C_0F16A190CF24 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
