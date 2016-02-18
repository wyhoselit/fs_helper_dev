namespace NetiqDbCodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ActionTmpl")]
    public partial class ActionTmpl
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public ActionTmpl()
        {
            ActionBaseScripts = new HashSet<ActionBaseScript>();
            ActionParentProperties = new HashSet<ActionParentProperty>();
        }

        [Key]
        public int ActionID { get; set; }

        public int? ParentActionID { get; set; }

        [Required]
        [StringLength(256)]
        public string ActionName { get; set; }

        public int OwnerJobID { get; set; }

        public int ActionIdx { get; set; }

        public int? VirtualJobID { get; set; }

        public int ChildInvokeCount { get; set; }

        public int? BiasedTime { get; set; }

        public int? ActionDefXMLPt { get; set; }

        public int? LastSubmitTime { get; set; }

        public int? LastCompletionTime { get; set; }

        public int? ModificationTime { get; set; }

        public int? PropID { get; set; }

        public byte? QDW_Flag { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ActionBaseScript> ActionBaseScripts { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ActionParentProperty> ActionParentProperties { get; set; }

        public virtual Job Job { get; set; }

        public virtual Prop Prop { get; set; }
    }
}
