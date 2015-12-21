namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_System$NetworkManagement$NetworkAdapter")]
    public partial class MTV_System_NetworkManagement_NetworkAdapter
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string ConnectionType_11F3E366_768F_B9B2_981B_D76E3134BFF9 { get; set; }

        [StringLength(256)]
        public string Description_320F05C1_078A_56E4_E9D4_66B7BE15995B { get; set; }

        [StringLength(256)]
        public string DuplexMode_0620ED44_A0A7_0FB3_9EA1_0CA4541F0633 { get; set; }

        [StringLength(256)]
        public string DuplexSource_BE3BEF00_E52F_F459_96A6_80E40EAD4AA0 { get; set; }

        [StringLength(256)]
        public string Index_4BE271B0_C7B6_0F7F_C353_EBF953814EC1 { get; set; }

        [StringLength(256)]
        public string InterfaceAlias_2035543B_5D9B_0F67_CFFB_A88CFA5FECF4 { get; set; }

        [StringLength(38)]
        public string InterfaceNumber_43A7A034_C295_70A1_DDCB_D2804DF4749F { get; set; }

        public bool? IsConnector_AA43610E_FBCB_C623_7C0D_DBFD9E958EC0 { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string Key_56E2F5F2_6ADC_E2CB_47A7_6E05FC1E614B { get; set; }

        public double? MaxSpeed_52CDACE5_DDB8_8E57_9652_EE3D8E7EDDF3 { get; set; }

        public int? MaxTransferUnit_A9729253_9250_0A7A_2861_108AC35A3466 { get; set; }

        public int? Mib2IfType_21173373_B321_8F94_50AC_0AB67AD5EDBF { get; set; }

        [StringLength(256)]
        public string Mode_FF09B78B_0073_E3B1_65F2_9AFB7C4DDB64 { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Type_04643D19_CF43_9BA0_9061_415EEBDDA965 { get; set; }

        [StringLength(38)]
        public string PortNumber_465D8CEE_772F_2E64_5A53_850171491673 { get; set; }

        [StringLength(256)]
        public string MIB2CommonFaultIndex_3252C1D3_AAC4_8EAC_58FF_85888A2133AA { get; set; }

        [StringLength(256)]
        public string CiscoBPXFaultIndex_02167180_623A_98FD_DCBD_40463FB5DFF3 { get; set; }

        [StringLength(256)]
        public string AlcatelTimexFaultIndex_5AD4529A_27FA_16D3_82A9_62E88933DD09 { get; set; }

        [StringLength(256)]
        public string DLCIMIB2FaultIndex_1B7EBDE7_6CCD_33DA_DAA9_425A2AA693B5 { get; set; }

        [StringLength(256)]
        public string TopspinInterfaceIBFaultIndex_AFB3F812_ECAC_E1A5_B40B_71DCC3FCC23E { get; set; }

        [StringLength(256)]
        public string TransmissionDS3FaultIndex_77706098_C484_E2AF_0688_71AE8076E52F { get; set; }

        [StringLength(256)]
        public string SynOptics3000TokenRingFaultIndex_F6F7F4D0_C184_DFD5_8D7E_2FDC96A04B73 { get; set; }

        [StringLength(256)]
        public string LAPDFaultIndex_D36EE243_0F07_BABC_FFA9_7E242CFE00BF { get; set; }

        [StringLength(256)]
        public string TopspinInterfaceETHFaultIndex_2979E159_7883_4A88_45B2_592AF4621D83 { get; set; }

        [StringLength(256)]
        public string Blade8124FaultIndex_9FE7FAD3_7A89_7D20_4C39_FEC06CAA29E1 { get; set; }

        [StringLength(256)]
        public string HuaweiMA56XXFaultIndex_B6E80670_C2F5_9EB6_2039_2189CD97C9A9 { get; set; }

        [StringLength(256)]
        public string NetScreenLoopBackFaultIndex_54FBE581_C7E7_ADC7_9A7B_09D670F323CA { get; set; }

        [StringLength(256)]
        public string NetScreenFaultIndex_6920C35C_A6AC_E189_14B6_0E078ACE50E4 { get; set; }

        [StringLength(256)]
        public string CosineVIfFaultIndex_DC345906_D5C2_8217_89D8_9F138B1018F3 { get; set; }

        [StringLength(256)]
        public string CosineEthSubIfFaultIndex_18A8E1E3_80F6_1171_3AD5_B6DA18A69250 { get; set; }

        [StringLength(256)]
        public string NetScreenTunnelFaultIndex_0AD25EEC_17E1_7EA1_F9B5_062080435ED3 { get; set; }

        [StringLength(256)]
        public string LarscomDS3FaultIndex_1BC3D41E_E00F_2009_7E31_8FF22991D776 { get; set; }

        [StringLength(256)]
        public string NetScreenNSRPInactiveFaultIndex_267C0E8C_76BA_1FDB_54E4_633720CB12FB { get; set; }

        [StringLength(256)]
        public string NetScreenNSRPActiveFaultIndex_BD1E5CC8_924B_0A81_C940_0588E6152CA5 { get; set; }

        [StringLength(256)]
        public string TransmissionDS1FaultIndex_447A6A6A_A0FC_A869_0F10_312BF07892E4 { get; set; }

        [StringLength(256)]
        public string LarscomDS1FaultIndex_53802CC4_2461_74EC_474C_B965417D2CD1 { get; set; }

        [StringLength(256)]
        public string SYMBOLFaultIndex_C37774CA_F8A3_CD41_AA42_5A1DF75E2758 { get; set; }

        [StringLength(256)]
        public string CiscoIKEFaultIndex_F177E1DE_B713_131D_E538_D3B5D7183D6C { get; set; }

        [StringLength(256)]
        public string CiscoIPSecFaultIndex_592AEDEC_2082_634F_2D67_F600A855E506 { get; set; }

        [StringLength(256)]
        public string CiscoSRPFaultIndex_FAECD122_D2FB_3F6D_151A_CAD2CC5679B2 { get; set; }

        [StringLength(256)]
        public string LAPDL1activeFaultIndex_35FAFCC6_C7FB_691B_B015_ED2020ACD541 { get; set; }

        [StringLength(256)]
        public string CiscoGSRFaultIndex_D8994FF7_314F_22FF_0DA3_36603A66AB3A { get; set; }

        [StringLength(256)]
        public string WellfleetRouterFaultIndex_2BAF41F4_5BC7_9870_7144_CEB7B4411B24 { get; set; }

        [StringLength(256)]
        public string JuniperMPLSFaultIndex_58B8C276_CDA7_B5DF_C690_1335EF198266 { get; set; }

        [StringLength(256)]
        public string BroadcomFaultIndex_561EEA6B_D82B_26D3_6342_3DA549004B6F { get; set; }

        [StringLength(256)]
        public string FDDIFaultIndex_73091869_81EB_CEDC_C58D_52868FA75AF7 { get; set; }

        [StringLength(256)]
        public string SynOptics5000TokenRingFaultIndex_BC1527BD_1468_37E0_2661_C31BC5255591 { get; set; }

        [StringLength(256)]
        public string CabletronMMACFaultIndex_DBBC467B_3590_10A9_52C7_4827C9E23708 { get; set; }

        [StringLength(256)]
        public string SynOptics3000FaultIndex_E0C09920_C9A4_86D0_16A1_9E685471495B { get; set; }

        [StringLength(256)]
        public string ECIDSLFaultIndex_CB7E3B65_5835_40B8_E38D_E8B5C2A5ABE2 { get; set; }

        [StringLength(256)]
        public string AIHubFaultIndex_A356990D_7B47_A2F2_11FD_D78EF6D4301B { get; set; }

        [StringLength(256)]
        public string KENTROXFaultIndex_6B22AF57_0D9D_8E86_E76B_EE30A58DC6F5 { get; set; }

        [StringLength(256)]
        public string SynOpticsLSFaultIndex_9181D7B5_1E9A_7AC4_6C45_4240CB9A7B3A { get; set; }

        [StringLength(256)]
        public string LucentP550FaultIndex_F0C8F712_A9B5_4986_55A6_1A7473FAA06B { get; set; }

        [StringLength(256)]
        public string SynOptics5000FaultIndex_0706E24C_DD4B_9994_0125_8AD94E721F22 { get; set; }

        [StringLength(256)]
        public string BrocadeFaultIndex_6756A40C_DDA1_5B61_3475_353846A825EE { get; set; }

        [StringLength(256)]
        public string Blade8264FaultIndex_0C80186A_5939_3604_52F2_1A652AD2D5A2 { get; set; }

        [StringLength(256)]
        public string ForeATMFaultIndex_F49BA76F_8B49_F717_08C7_22A2A4569E42 { get; set; }

        [StringLength(256)]
        public string LucentLannetFaultIndex_36DBAF19_DB91_3D58_120E_6CF5F7B15665 { get; set; }

        [StringLength(256)]
        public string FibreChannelMGMT8888FaultIndex_50C744A1_3EF2_5BBF_0A8C_FBC9FFB0F3A0 { get; set; }

        [StringLength(256)]
        public string AdtranFaultIndex_B79B5938_6B8C_825F_172B_F06C87F49F19 { get; set; }

        [StringLength(256)]
        public string ECINIFaultIndex_9E3D0BA8_DB13_132C_A150_EBA1B94FE196 { get; set; }

        [StringLength(256)]
        public string FibreChannelMGMTFaultIndex_8476E762_A790_33F4_F6DE_9189DEF2774E { get; set; }

        [StringLength(256)]
        public string DeviceKey_D4E7B84A_973C_DBF0_F22B_3D2000512EF8 { get; set; }
    }
}
