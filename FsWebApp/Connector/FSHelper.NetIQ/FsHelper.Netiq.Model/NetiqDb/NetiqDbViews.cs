namespace FsHelper.Netiq.Model
{
    #region

    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    #endregion
     [Table("Views")]
    public class NetiqDbViews
    {
        //[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        [Key]
        public int ViewID { get; set; }

        [Required]
        [StringLength(20)]
        public string Name { get; set; }

        [Required]
        [MaxLength(85)]
        public byte[] CreateUserID { get; set; }

        public int CreateTime { get; set; }

        public int? MapID { get; set; }

        public int RootObjID { get; set; }

        public int ModificationTime { get; set; }

        [StringLength(40)]
        public string ViewType { get; set; }

        public int Status { get; set; }

        public virtual Object Object { get; set; }

        //[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        //public virtual ICollection<Query> Queries { get; set; }

        //[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        //public virtual ICollection<SRoleView> SRoleViews { get; set; }

        //public virtual CC_ViewWithServerMembershipChange CC_ViewWithServerMembershipChange { get; set; }

        //[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        //public virtual ICollection<ViewHierarchy> ViewHierarchies { get; set; }

        //[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        //public virtual ICollection<ViewServerObject> ViewServerObjects { get; set; }
    }
}