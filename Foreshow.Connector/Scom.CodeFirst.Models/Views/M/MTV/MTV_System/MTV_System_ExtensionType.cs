namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_System$ExtensionType")]
    public partial class MTV_System_ExtensionType
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        public string BaseIdentity_5B48E94A_0EC0_9F1D_C1B3_35969B27B0E1 { get; set; }

        [StringLength(256)]
        public string FieldName_07CC2A2B_4188_1F9F_9216_0B9228AC467C { get; set; }

        public int? FieldOrder_9742FD95_5DFF_90A7_CCB3_7D81B4CCB2A1 { get; set; }

        [StringLength(256)]
        public string FieldType_F15E6499_71AE_3D8F_867C_E2E33D7E1DAD { get; set; }

        [Key]
        [Column(Order = 1)]
        public string Identity_AD79A319_7C19_CB42_6E0A_DC39940CCEBE { get; set; }

        public string Metadata_A6D11B58_5191_E52C_B40A_02F485C368F7 { get; set; }

        public string ParentIdentity_6C550966_1A8A_7A8F_03EE_92DECB5C1DC4 { get; set; }

        [Key]
        [Column(Order = 2)]
        public string RootIdentity_BDD07515_42C6_E252_17E3_C11663761707 { get; set; }
    }
}
