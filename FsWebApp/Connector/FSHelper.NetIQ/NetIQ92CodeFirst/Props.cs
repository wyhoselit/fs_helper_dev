namespace NetIQ92CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Props
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Props()
        {
            ActionParentProperty = new HashSet<ActionParentProperty>();
            ActionTmpl = new HashSet<ActionTmpl>();
            Job = new HashSet<Job>();
            ParentJobProperty = new HashSet<ParentJobProperty>();
        }

        [Key]
        public int PropID { get; set; }

        public int? DataSourceXMLPt { get; set; }

        public int? ParameterXMLPt { get; set; }

        public int? ScheduleXMLPt { get; set; }

        public int? AdvanceXMLPt { get; set; }

        public int? ActionDefXMLPt { get; set; }

        public int? PrivateObjListXMLPt { get; set; }

        public int? ReservedInteger1 { get; set; }

        public int? ReservedInteger2 { get; set; }

        [StringLength(255)]
        public string ReservedVarchar { get; set; }

        public int? DiscoveryXMLPt { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ActionParentProperty> ActionParentProperty { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ActionTmpl> ActionTmpl { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Job> Job { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ParentJobProperty> ParentJobProperty { get; set; }
    }
}
