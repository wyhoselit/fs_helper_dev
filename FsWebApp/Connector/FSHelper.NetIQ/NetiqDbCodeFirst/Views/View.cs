namespace NetiqDbCodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class View
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public View()
        {
            Queries = new HashSet<Query>();
            SRoleViews = new HashSet<SRoleView>();
            ViewHierarchies = new HashSet<ViewHierarchy>();
            ViewServerObjects = new HashSet<ViewServerObject>();
        }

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

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Query> Queries { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<SRoleView> SRoleViews { get; set; }

        public virtual CC_ViewWithServerMembershipChange CC_ViewWithServerMembershipChange { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ViewHierarchy> ViewHierarchies { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ViewServerObject> ViewServerObjects { get; set; }
    }
}
