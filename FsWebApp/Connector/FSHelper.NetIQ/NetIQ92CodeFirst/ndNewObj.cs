namespace NetIQ92CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ndNewObj")]
    public partial class ndNewObj
    {
        [Key]
        public int ndid { get; set; }

        public int? objid { get; set; }

        [Required]
        [StringLength(128)]
        public string name { get; set; }

        public int typeid { get; set; }

        public int platform { get; set; }

        [Required]
        [StringLength(128)]
        public string p_name { get; set; }

        public int p_typeid { get; set; }

        public int disctime { get; set; }

        [StringLength(128)]
        public string str1 { get; set; }

        [StringLength(128)]
        public string str2 { get; set; }

        [StringLength(128)]
        public string str3 { get; set; }

        [StringLength(128)]
        public string str4 { get; set; }

        [StringLength(128)]
        public string str5 { get; set; }

        [StringLength(128)]
        public string str6 { get; set; }

        [StringLength(128)]
        public string str7 { get; set; }

        [StringLength(128)]
        public string str8 { get; set; }

        [StringLength(40)]
        public string typename { get; set; }

        [StringLength(40)]
        public string p_typename { get; set; }

        [StringLength(255)]
        public string objpath { get; set; }

        [StringLength(255)]
        public string objpath2 { get; set; }

        public int? iconid { get; set; }

        public int? level_no { get; set; }

        public int? LinkID { get; set; }

        [StringLength(128)]
        public string RenameFrom { get; set; }

        public int? MoveTo { get; set; }

        public int? MoveFrom { get; set; }

        [StringLength(50)]
        public string Operation { get; set; }
    }
}
