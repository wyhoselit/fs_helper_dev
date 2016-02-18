namespace NetiqDbCodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Prop
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Prop()
        {
            ActionParentProperties = new HashSet<ActionParentProperty>();
            ActionTmpls = new HashSet<ActionTmpl>();
            Jobs = new HashSet<Job>();
            ParentJobProperties = new HashSet<ParentJobProperty>();
        }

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
        public virtual ICollection<ActionParentProperty> ActionParentProperties { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ActionTmpl> ActionTmpls { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Job> Jobs { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ParentJobProperty> ParentJobProperties { get; set; }
    }
}
