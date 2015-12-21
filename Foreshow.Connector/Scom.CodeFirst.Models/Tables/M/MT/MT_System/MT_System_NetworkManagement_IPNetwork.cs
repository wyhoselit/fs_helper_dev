namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_System$NetworkManagement$IPNetwork")]
    public partial class MT_System_NetworkManagement_IPNetwork
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [Required]
        [StringLength(256)]
        public string Key_964DA60D_F9AE_32BC_AC16_AA8E0C182B95 { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Description_026A7983_1951_571A_FAEF_C722B828C560 { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string NetworkNumber_9B90ED00_A4FC_1D83_5404_22C28250DD69 { get; set; }

        [StringLength(256)]
        public string Netmask_9DD3CC1B_551D_CDF8_4997_A086ACC09CEE { get; set; }

        [StringLength(256)]
        public string Tag_1B41FEBA_D68B_5164_DEB1_D4FAA62833C3 { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
