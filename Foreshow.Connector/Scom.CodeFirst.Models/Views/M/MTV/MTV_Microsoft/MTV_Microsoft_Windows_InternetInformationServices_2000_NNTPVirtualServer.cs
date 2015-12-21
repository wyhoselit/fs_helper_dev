namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Microsoft$Windows$InternetInformationServices$2000$NNTPVirtualServer")]
    public partial class MTV_Microsoft_Windows_InternetInformationServices_2000_NNTPVirtualServer
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        public bool? AllowAnonymous_B4701A20_09AC_3737_2F02_977F250E6804 { get; set; }

        [StringLength(255)]
        public string ArticleTable_4DB0D61F_606E_C1DC_D43F_2EDF8931EA51 { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public int? ClientPostHardLimit_35D503E3_9845_8148_4D5D_1547DD7B407B { get; set; }

        public int? ClientPostSoftLimit_8F8725CB_4E36_9A80_2E47_3302DFD1D6A6 { get; set; }

        [StringLength(255)]
        public string Description_75A30386_D57F_3E73_0797_2D4D71391CBB { get; set; }

        public int? FeedPostHardLimit_36B8A7E2_A330_5A6F_1600_EDE92E2E2E61 { get; set; }

        public int? FeedPostSoftLimit_1A92540C_8431_155E_0393_1B1A9EB0C5FB { get; set; }

        [StringLength(255)]
        public string LogFileDirectory_B6CBC3E8_7961_3111_DFA7_0D62E1AD8972 { get; set; }

        [StringLength(255)]
        public string LogFilePattern_53E631DA_7BF0_CD55_BE18_C0FD44190F51 { get; set; }

        public int? LogFileType_9E500723_0E82_0107_6F24_6CF22B13EE7F { get; set; }

        public bool? LoggingEnabled_44AD956F_C029_C873_72C6_AB7BDC6F2C0D { get; set; }

        public int? MaxMessageSize_A5ABA6B4_5806_3C4D_26FF_577BFF31756D { get; set; }

        [StringLength(255)]
        public string NewsDropDirectory_19F3DDA0_3657_50AA_7BF7_F36F8C057651 { get; set; }

        [StringLength(255)]
        public string NewsFailedPickupDirectory_2D2C4FD1_2C12_68D5_5F42_5977ED150216 { get; set; }

        [StringLength(255)]
        public string NewsPickupDirectory_F5607557_BAB1_D452_612B_D31D2C7061D5 { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(255)]
        public string NTAuthenticationProviders_470258C2_DA2B_3C70_BE93_D83C5036BF7A { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(255)]
        public string Path_9320D938_5F69_3E30_7B86_B3981E36607D { get; set; }

        [StringLength(255)]
        public string PerfCounterInstance_73EB0488_CC10_9784_7C44_07A412853A41 { get; set; }

        [StringLength(255)]
        public string SecureBindings_8818BA2F_DFD4_1FEC_3B1D_0CA2EB8AA436 { get; set; }

        [StringLength(255)]
        public string ServerBindings_5C41806E_03EC_838A_D71E_B029330A0F87 { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(255)]
        public string SiteID_978470B8_D39F_4EE5_95B9_58E394DACB2A { get; set; }

        [StringLength(256)]
        public string PrincipalName { get; set; }
    }
}
