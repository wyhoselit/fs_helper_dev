namespace NetiqDbCodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class QDW_Object
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int NQObjID { get; set; }

        [Key]
        [Column(Order = 1)]
        public string Name { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int TypeID { get; set; }

        [StringLength(40)]
        public string TypeName { get; set; }

        [StringLength(40)]
        public string ParentTypeName { get; set; }

        [Key]
        [Column(Order = 3)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int DiscoveryTime { get; set; }

        [Key]
        [Column(Order = 4)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Status { get; set; }

        [StringLength(128)]
        public string String1 { get; set; }

        [StringLength(128)]
        public string String2 { get; set; }

        [StringLength(128)]
        public string String3 { get; set; }

        [StringLength(128)]
        public string String4 { get; set; }

        [StringLength(128)]
        public string String5 { get; set; }

        [StringLength(128)]
        public string String6 { get; set; }

        [StringLength(128)]
        public string String7 { get; set; }

        [StringLength(128)]
        public string String8 { get; set; }

        public int? RootMachineObjID { get; set; }

        [StringLength(128)]
        public string RootMachineName { get; set; }

        [Key]
        [Column(Order = 5)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ModificationTime { get; set; }

        public int? RootSrvObjID { get; set; }

        [StringLength(128)]
        public string RootSrvName { get; set; }

        [StringLength(128)]
        public string ApplicationLevel { get; set; }

        [StringLength(128)]
        public string LeafLevel { get; set; }
    }
}
