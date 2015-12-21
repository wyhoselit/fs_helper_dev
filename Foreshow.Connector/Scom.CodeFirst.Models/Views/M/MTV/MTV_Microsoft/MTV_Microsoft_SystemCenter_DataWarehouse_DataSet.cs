namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MTV_Microsoft$SystemCenter$DataWarehouse$DataSet")]
    public partial class MTV_Microsoft_SystemCenter_DataWarehouse_DataSet
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(255)]
        public string Description_F75FC83D_B93B_96AF_A9EC_5AC7748A5060 { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(40)]
        public string InstanceGuid_E0AF8C10_E8B9_0967_AC26_E51D72199F80 { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }
    }
}
