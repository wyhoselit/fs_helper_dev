namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Microsoft$SystemCenter$UnixProcess")]
    public partial class MTV_Microsoft_SystemCenter_UnixProcess
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        [StringLength(256)]
        public string AlertSeverity_61F22410_589C_5634_78EF_F6389F6AB051 { get; set; }

        [StringLength(256)]
        public string ArgumentsFilterExpression_1F41F3E9_35BE_2A81_180B_A9BA6D5BD769 { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public int? MaxProcessCount_F66FD5E4_9994_5D03_70EC_1FEC8E6CF714 { get; set; }

        public int? MinProcessCount_23798EE2_8EF7_FECB_7F6C_7AE64F618797 { get; set; }

        [StringLength(256)]
        public string MonitoringTargetId_B692FCD2_ECE6_B422_2988_02A4D037FBC7 { get; set; }

        [StringLength(256)]
        public string MonitoringTargetName_24968943_7ABD_FD0A_7D3F_A69767698D72 { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string ProcessName_3BA74C12_0C0F_658A_406F_3E79F2299700 { get; set; }

        [StringLength(256)]
        public string PrincipalName_9B69B803_AA0A_3726_252F_5CA384AA5F58 { get; set; }
    }
}
