namespace Scom.CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class MT_WatsonBucket_Log
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long EntityChangeLogId { get; set; }

        public Guid BaseManagedEntityId { get; set; }

        [StringLength(256)]
        public string Pre_Parameter9 { get; set; }

        [StringLength(256)]
        public string Post_Parameter9 { get; set; }

        [StringLength(256)]
        public string Pre_AppName { get; set; }

        [StringLength(256)]
        public string Post_AppName { get; set; }

        public Guid? Pre_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        public Guid? Post_ObjectStatus_4AE3E5FE_BC03_1336_0A45_80BF58DEE57B { get; set; }

        [StringLength(256)]
        public string Pre_BucketType { get; set; }

        [StringLength(256)]
        public string Post_BucketType { get; set; }

        [StringLength(256)]
        public string Pre_Parameter4 { get; set; }

        [StringLength(256)]
        public string Post_Parameter4 { get; set; }

        [StringLength(3)]
        public string Pre_CustomMemoryDump { get; set; }

        [StringLength(3)]
        public string Post_CustomMemoryDump { get; set; }

        [StringLength(256)]
        public string Pre_Parameter5 { get; set; }

        [StringLength(256)]
        public string Post_Parameter5 { get; set; }

        [StringLength(256)]
        public string Pre_Parameter11 { get; set; }

        [StringLength(256)]
        public string Post_Parameter11 { get; set; }

        [StringLength(256)]
        public string Pre_MSResponseUrl { get; set; }

        [StringLength(256)]
        public string Post_MSResponseUrl { get; set; }

        public bool? Pre_CustomGetCurrentOfficeDoc { get; set; }

        public bool? Post_CustomGetCurrentOfficeDoc { get; set; }

        public int? Pre_MSBucketTable { get; set; }

        public int? Post_MSBucketTable { get; set; }

        public int? Pre_MSBucket { get; set; }

        public int? Post_MSBucket { get; set; }

        [StringLength(256)]
        public string Pre_Parameter2 { get; set; }

        [StringLength(256)]
        public string Post_Parameter2 { get; set; }

        public bool? Pre_MSGetCurrentOfficeDoc { get; set; }

        public bool? Post_MSGetCurrentOfficeDoc { get; set; }

        [StringLength(256)]
        public string Pre_AppVer { get; set; }

        [StringLength(256)]
        public string Post_AppVer { get; set; }

        public string Pre_CustomRegKey { get; set; }

        public string Post_CustomRegKey { get; set; }

        [StringLength(256)]
        public string Pre_Parameter10 { get; set; }

        [StringLength(256)]
        public string Post_Parameter10 { get; set; }

        public string Pre_MSRegKey { get; set; }

        public string Post_MSRegKey { get; set; }

        [StringLength(256)]
        public string Pre_SelectedCollectionResponseType { get; set; }

        [StringLength(256)]
        public string Post_SelectedCollectionResponseType { get; set; }

        public string Pre_MSWQL { get; set; }

        public string Post_MSWQL { get; set; }

        public Guid? Pre_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public Guid? Post_AssetStatus_B6E7674B_684A_040D_30B8_D1B42CCB3BC6 { get; set; }

        public string Pre_CustomWQL { get; set; }

        public string Post_CustomWQL { get; set; }

        public string Pre_CustomGetFile { get; set; }

        public string Post_CustomGetFile { get; set; }

        [StringLength(256)]
        public string Pre_CustomResponseUrl { get; set; }

        [StringLength(256)]
        public string Post_CustomResponseUrl { get; set; }

        [StringLength(256)]
        public string Pre_MSDisplayType { get; set; }

        [StringLength(256)]
        public string Post_MSDisplayType { get; set; }

        [StringLength(256)]
        public string Pre_SelectedSolutionResponseType { get; set; }

        [StringLength(256)]
        public string Post_SelectedSolutionResponseType { get; set; }

        [StringLength(256)]
        public string Pre_Parameter8 { get; set; }

        [StringLength(256)]
        public string Post_Parameter8 { get; set; }

        public string Pre_MSGetFile { get; set; }

        public string Post_MSGetFile { get; set; }

        public string Pre_CustomRegTree { get; set; }

        public string Post_CustomRegTree { get; set; }

        public string Pre_CustomGetFileVersion { get; set; }

        public string Post_CustomGetFileVersion { get; set; }

        [StringLength(3)]
        public string Pre_MSMemoryDump { get; set; }

        [StringLength(3)]
        public string Post_MSMemoryDump { get; set; }

        [StringLength(256)]
        public string Pre_Parameter1 { get; set; }

        [StringLength(256)]
        public string Post_Parameter1 { get; set; }

        [StringLength(256)]
        public string Pre_Parameter6 { get; set; }

        [StringLength(256)]
        public string Post_Parameter6 { get; set; }

        [StringLength(4000)]
        public string Pre_DisplayName { get; set; }

        [StringLength(4000)]
        public string Post_DisplayName { get; set; }

        [StringLength(4000)]
        public string Pre_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(4000)]
        public string Post_Notes_5CFC0E2A_AB82_5830_D4BB_0596CBED1984 { get; set; }

        [StringLength(256)]
        public string Pre_Parameter3 { get; set; }

        [StringLength(256)]
        public string Post_Parameter3 { get; set; }

        [StringLength(256)]
        public string Pre_Parameter7 { get; set; }

        [StringLength(256)]
        public string Post_Parameter7 { get; set; }

        public string Pre_MSGetFileVersion { get; set; }

        public string Post_MSGetFileVersion { get; set; }

        public string Pre_MSRegTree { get; set; }

        public string Post_MSRegTree { get; set; }

        public virtual EntityChangeLog EntityChangeLog { get; set; }
    }
}
