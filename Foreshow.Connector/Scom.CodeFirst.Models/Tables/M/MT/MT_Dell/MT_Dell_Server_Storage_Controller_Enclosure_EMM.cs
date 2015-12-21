namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Dell$Server$Storage$Controller$Enclosure$EMM")]
    public partial class MT_Dell_Server_Storage_Controller_Enclosure_EMM
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string FirmwareVersion_4C0375B8_2092_DE44_BDF8_7DF75D4D2057 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [Required]
        [StringLength(256)]
        public string ID_AD865415_4885_D15C_B4E6_B93749C27EB9 { get; set; }

        [StringLength(256)]
        public string PartNumber_7DE4FC48_BD8C_C40B_778A_3433840B39B3 { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
