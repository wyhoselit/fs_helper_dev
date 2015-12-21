namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class MT_WatsonBucket
    {
        [Key]
        public Guid BaseManagedEntityId { get; set; }

        [Required]
        [StringLength(256)]
        public string Parameter9 { get; set; }

        [StringLength(256)]
        public string AppName { get; set; }

        public Guid? ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [Required]
        [StringLength(256)]
        public string BucketType { get; set; }

        [Required]
        [StringLength(256)]
        public string Parameter4 { get; set; }

        [StringLength(3)]
        public string CustomMemoryDump { get; set; }

        [Required]
        [StringLength(256)]
        public string Parameter5 { get; set; }

        [Required]
        [StringLength(256)]
        public string Parameter11 { get; set; }

        [StringLength(256)]
        public string MSResponseUrl { get; set; }

        public bool? CustomGetCurrentOfficeDoc { get; set; }

        public int? MSBucketTable { get; set; }

        public int? MSBucket { get; set; }

        [Required]
        [StringLength(256)]
        public string Parameter2 { get; set; }

        public bool? MSGetCurrentOfficeDoc { get; set; }

        [StringLength(256)]
        public string AppVer { get; set; }

        public string CustomRegKey { get; set; }

        [Required]
        [StringLength(256)]
        public string Parameter10 { get; set; }

        public string MSRegKey { get; set; }

        [StringLength(256)]
        public string SelectedCollectionResponseType { get; set; }

        public string MSWQL { get; set; }

        public Guid? AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public string CustomWQL { get; set; }

        public string CustomGetFile { get; set; }

        [StringLength(256)]
        public string CustomResponseUrl { get; set; }

        [StringLength(256)]
        public string MSDisplayType { get; set; }

        [StringLength(256)]
        public string SelectedSolutionResponseType { get; set; }

        [Required]
        [StringLength(256)]
        public string Parameter8 { get; set; }

        public string MSGetFile { get; set; }

        public string CustomRegTree { get; set; }

        public string CustomGetFileVersion { get; set; }

        [StringLength(3)]
        public string MSMemoryDump { get; set; }

        [Required]
        [StringLength(256)]
        public string Parameter1 { get; set; }

        [Required]
        [StringLength(256)]
        public string Parameter6 { get; set; }

        [StringLength(4000)]
        public string DisplayName { get; set; }

        [StringLength(4000)]
        public string Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [Required]
        [StringLength(256)]
        public string Parameter3 { get; set; }

        [Required]
        [StringLength(256)]
        public string Parameter7 { get; set; }

        public string MSGetFileVersion { get; set; }

        public string MSRegTree { get; set; }

        public virtual BaseManagedEntity BaseManagedEntity { get; set; }
    }
}
