namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Dell$Server$Storage$Controller$Enclosure")]
    public partial class MTV_Dell_Server_Storage_Controller_Enclosure
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        [StringLength(256)]
        public string AssetName_A599F4E4_2BC1_FF13_351E_828CAFB50A33 { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string AssetTag_933780E8_0876_9303_D583_A35ABFAA1A9F { get; set; }

        [StringLength(256)]
        public string BackplanePartNum_7E7E784C_ADA8_06DA_E601_4419A7136D2E { get; set; }

        [StringLength(256)]
        public string Configuration_7A4C9AD5_5D8E_9FFC_2A06_B87DB4492B77 { get; set; }

        [StringLength(256)]
        public string Connector_B8D28D9E_98C2_3BF6_9D2F_15511F01E87B { get; set; }

        [StringLength(256)]
        public string EnclosurePartNum_CE86E02A_8DDC_E3CB_8F85_865D40179BF5 { get; set; }

        [StringLength(256)]
        public string FirmwareVersion_2AF306E4_E2CA_3E7E_8C5C_0F16A190CF24 { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string ID_2921787B_6112_9292_A554_4943965E9635 { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string ProductName_9D39E541_712D_69B2_9E03_2B9ED5D55BFD { get; set; }

        [StringLength(256)]
        public string SASAddress_F4FA7E28_4A63_D5DE_0481_433C2F451C4F { get; set; }

        [StringLength(256)]
        public string ServiceTag_88B61F89_E91F_F4E7_5DD7_05F2E40B1E44 { get; set; }

        [StringLength(256)]
        public string SplitbusPartNum_7ED06508_0AFC_CB1C_B776_68375E2519B2 { get; set; }

        [StringLength(256)]
        public string TargetID_FFB9BBB2_CAA8_906E_F7FC_0A54F5095F34 { get; set; }

        [StringLength(256)]
        public string WiredOrder_62D520E1_EB25_5D39_DDC7_0B800A2A171D { get; set; }

        [StringLength(256)]
        public string ID_FBA105D8_1DEB_01B3_BD50_57A5B9BB73AE { get; set; }

        [StringLength(256)]
        public string DeviceID_658DE30B_203C_2240_9788_408C99CC0367 { get; set; }

        [StringLength(256)]
        public string ID_6310613B_52DC_0450_1BFF_A97FAC0DAC9F { get; set; }

        [StringLength(256)]
        public string PrincipalName { get; set; }
    }
}
