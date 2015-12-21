namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Microsoft$Windows$InternetInformationServices$6$2$WebSite")]
    public partial class MTV_Microsoft_Windows_InternetInformationServices_6_2_WebSite
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        public bool? AllowKeepAlive_CB3CEA7E_AEAF_D4FC_75A4_086B67D84874 { get; set; }

        [StringLength(255)]
        public string AnonymousUsername_1FD1AEAA_7EE7_9537_DBBC_D80FD2327BD3 { get; set; }

        [StringLength(255)]
        public string ApplicationPoolName_77012D81_7141_5798_9975_A874BC5B0018 { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public bool? BITS_0E0D7F47_7A5E_C2D5_4C0F_040039EB16BD { get; set; }

        public bool? CacheISAPI_D5BE6C41_4477_FEDF_3846_6903C1E8DCDB { get; set; }

        public int? ConnectionTimeout_32DB5C90_1858_825F_323B_81EF98DF1FAA { get; set; }

        [StringLength(255)]
        public string Description_7FEEF780_F4BD_AF93_ED3F_F026EEAAEAEA { get; set; }

        [StringLength(255)]
        public string FailedRequestTracingDirectory_E32C8034_3E6F_8602_55A2_57E2C506B47B { get; set; }

        public bool? FailedRequestTracingEnabled_1410C02F_200C_50C9_D84A_74A15DCB6EF3 { get; set; }

        [StringLength(255)]
        public string ID_73933764_3011_C1E1_9457_1094E630814C { get; set; }

        [StringLength(255)]
        public string LogFileDirectory_0499BCD1_1959_14CC_AEB8_0A5CC9AC09D3 { get; set; }

        [StringLength(255)]
        public string LogFilePattern_F9010406_C764_2177_AF04_7BAA557EA565 { get; set; }

        public int? LogFileType_225A3B0D_83C2_1464_86E7_ADFD092FDD4F { get; set; }

        public bool? LoggingEnabled_4C890BD5_BB42_71D3_0E1F_2B81D7F4D533 { get; set; }

        public int? MaxConnections_367AB9D2_4D88_BA32_2ED5_C70F4436ECD6 { get; set; }

        public int? MaximumBandwidth_E0028B44_0C02_84FB_D209_B199EE561E36 { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(255)]
        public string Path_21E71E34_E24F_B3EC_B0EB_4670B79C9382 { get; set; }

        [StringLength(255)]
        public string PerfCounterInstance_3ED48D56_FC50_2095_36CF_E234A8364EB8 { get; set; }

        [StringLength(255)]
        public string SecureBindings_2E74C8E2_10D2_C660_8830_8E5FCB89370B { get; set; }

        [StringLength(255)]
        public string ServerBindings_D7395056_0D1D_173F_8422_9CE9F7639D13 { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(255)]
        public string SiteID_4FAF92F9_9DB4_CAE8_F1E9_CFA1D533A3AD { get; set; }

        public bool? StartAutomatically_414060CA_72AF_3B79_4AE4_B4F6B2943127 { get; set; }

        [StringLength(255)]
        public string URL_37D4519B_66C3_04E9_4DAA_501B4DD223CB { get; set; }

        [StringLength(256)]
        public string PrincipalName { get; set; }
    }
}
