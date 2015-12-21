namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class MTV_WatsonBucket
    {
        [Key]
        [Column(Order = 0)]
        public Guid BaseManagedEntityId { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        [StringLength(256)]
        public string AppName { get; set; }

        [StringLength(256)]
        public string AppVer { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(256)]
        public string BucketType { get; set; }

        public bool? CustomGetCurrentOfficeDoc { get; set; }

        public string CustomGetFile { get; set; }

        public string CustomGetFileVersion { get; set; }

        [StringLength(3)]
        public string CustomMemoryDump { get; set; }

        public string CustomRegKey { get; set; }

        public string CustomRegTree { get; set; }

        [StringLength(256)]
        public string CustomResponseUrl { get; set; }

        public string CustomWQL { get; set; }

        public int? MSBucket { get; set; }

        public int? MSBucketTable { get; set; }

        [StringLength(256)]
        public string MSDisplayType { get; set; }

        public bool? MSGetCurrentOfficeDoc { get; set; }

        public string MSGetFile { get; set; }

        public string MSGetFileVersion { get; set; }

        [StringLength(3)]
        public string MSMemoryDump { get; set; }

        public string MSRegKey { get; set; }

        public string MSRegTree { get; set; }

        [StringLength(256)]
        public string MSResponseUrl { get; set; }

        public string MSWQL { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(256)]
        public string Parameter1 { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(256)]
        public string Parameter10 { get; set; }

        [Key]
        [Column(Order = 4)]
        [StringLength(256)]
        public string Parameter11 { get; set; }

        [Key]
        [Column(Order = 5)]
        [StringLength(256)]
        public string Parameter2 { get; set; }

        [Key]
        [Column(Order = 6)]
        [StringLength(256)]
        public string Parameter3 { get; set; }

        [Key]
        [Column(Order = 7)]
        [StringLength(256)]
        public string Parameter4 { get; set; }

        [Key]
        [Column(Order = 8)]
        [StringLength(256)]
        public string Parameter5 { get; set; }

        [Key]
        [Column(Order = 9)]
        [StringLength(256)]
        public string Parameter6 { get; set; }

        [Key]
        [Column(Order = 10)]
        [StringLength(256)]
        public string Parameter7 { get; set; }

        [Key]
        [Column(Order = 11)]
        [StringLength(256)]
        public string Parameter8 { get; set; }

        [Key]
        [Column(Order = 12)]
        [StringLength(256)]
        public string Parameter9 { get; set; }

        [StringLength(256)]
        public string SelectedCollectionResponseType { get; set; }

        [StringLength(256)]
        public string SelectedSolutionResponseType { get; set; }

        [StringLength(256)]
        public string ApplicationVersion { get; set; }

        [StringLength(256)]
        public string ApplicationName { get; set; }
    }
}
