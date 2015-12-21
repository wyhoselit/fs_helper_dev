namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MT_Dell$WindowsServer$BasicNetworkInterfaceUnit_Log")]
    public partial class MT_Dell_WindowsServer_BasicNetworkInterfaceUnit_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_DeviceID_A9D81FBD_C4D1_A8A7_E1C1_11DCE2758A52 { get; set; }

        [StringLength(256)]
        public string Post_DeviceID_A9D81FBD_C4D1_A8A7_E1C1_11DCE2758A52 { get; set; }

        [StringLength(256)]
        public string Pre_NetConnectionID_4CD0E26B_0803_490F_87B6_41F0E90F4F8B { get; set; }

        [StringLength(256)]
        public string Post_NetConnectionID_4CD0E26B_0803_490F_87B6_41F0E90F4F8B { get; set; }

        [StringLength(256)]
        public string Pre_Description_E4FDDE3D_5583_72E2_D9E7_0EDB8A09E44D { get; set; }

        [StringLength(256)]
        public string Post_Description_E4FDDE3D_5583_72E2_D9E7_0EDB8A09E44D { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [StringLength(256)]
        public string Pre_AdapterType_35A7690D_2AFB_1A8F_8655_9B32145326E5 { get; set; }

        [StringLength(256)]
        public string Post_AdapterType_35A7690D_2AFB_1A8F_8655_9B32145326E5 { get; set; }

        [StringLength(256)]
        public string Pre_Manufacturer_BA3F5C72_8C22_96CF_CA72_61947FABE648 { get; set; }

        [StringLength(256)]
        public string Post_Manufacturer_BA3F5C72_8C22_96CF_CA72_61947FABE648 { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string Pre_ServiceName_CEC15FD4_0E6E_6C5B_3CDE_682CEB2CB5BC { get; set; }

        [StringLength(256)]
        public string Post_ServiceName_CEC15FD4_0E6E_6C5B_3CDE_682CEB2CB5BC { get; set; }

        [StringLength(256)]
        public string Pre_MACAddress_C8B7F167_1C27_3E2E_97B0_0B9C4A97B420 { get; set; }

        [StringLength(256)]
        public string Post_MACAddress_C8B7F167_1C27_3E2E_97B0_0B9C4A97B420 { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
