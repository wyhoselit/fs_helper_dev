namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$IPv6Network")]
    public partial class MT_System_NetworkManagement_IPv6Network
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [Required]
        [StringLength(256)]
        public string Key_964DA60D_F9AE_32BC_AC16_AA8E0C182B95 { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public int? PrefixLength_2F97F2DF_E8A0_83D6_2ED8_4519F8A9648F { get; set; }

        [StringLength(256)]
        public string Description_026A7983_1951_571A_FAEF_C722B828C560 { get; set; }

        [StringLength(256)]
        public string NetworkNumber_D3DCB694_9E36_B696_B8BA_E502F76A653C { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
