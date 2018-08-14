namespace NetIQ92CodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Object")]
    public partial class Object
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Object()
        {
            CC_MGServer = new HashSet<CC_MGServer>();
            CC_MGServer1 = new HashSet<CC_MGServer>();
            CC_SGServerObject = new HashSet<CC_SGServerObject>();
            CC_SGServerObject1 = new HashSet<CC_SGServerObject>();
            CC_SGServerObject2 = new HashSet<CC_SGServerObject>();
            CC_SrvEventJobCount = new HashSet<CC_SrvEventJobCount>();
            JobObject = new HashSet<JobObject>();
            JobObject1 = new HashSet<JobObject>();
            KPW = new HashSet<KPW>();
            MCVersLang = new HashSet<MCVersLang>();
            ServerGroup = new HashSet<ServerGroup>();
            SGMember = new HashSet<SGMember>();
            ViewMember = new HashSet<ViewMember>();
            SExRight = new HashSet<SExRight>();
            timezone = new HashSet<timezone>();
            Views = new HashSet<Views>();
            ViewServerObject = new HashSet<ViewServerObject>();
        }

        [Key]
        public int ObjID { get; set; }

        [Required]
        [StringLength(128)]
        public string Name { get; set; }

        public int TypeID { get; set; }

        public int DiscoveryTime { get; set; }

        public int Status { get; set; }

        public int Platform { get; set; }

        public int Proxy { get; set; }

        public int C1EventCount { get; set; }

        public int C2EventCount { get; set; }

        public int C3EventCount { get; set; }

        public int C4EventCount { get; set; }

        public int JobCount { get; set; }

        public int? RootMachineObjID { get; set; }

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

        public int ModificationTime { get; set; }

        public int? RootSrvObjID { get; set; }

        public int? ParentObjID { get; set; }

        public int? FCObjID { get; set; }

        public int? ParentFCObjID { get; set; }

        public int? RootDeviceObjID { get; set; }

        public int? IconID { get; set; }

        [MaxLength(8000)]
        public byte[] PathID { get; set; }

        public int? LinkID { get; set; }

        public int? ProxyMachineObjID { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public int IsValid { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public int IsMachine { get; set; }

        public int? DiscoveryNodeID { get; set; }

        public Guid? DiscoveryToken { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CC_MGServer> CC_MGServer { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CC_MGServer> CC_MGServer1 { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CC_SGServerObject> CC_SGServerObject { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CC_SGServerObject> CC_SGServerObject1 { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CC_SGServerObject> CC_SGServerObject2 { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CC_SrvEventJobCount> CC_SrvEventJobCount { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<JobObject> JobObject { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<JobObject> JobObject1 { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<KPW> KPW { get; set; }

        public virtual machineinfo machineinfo { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MCVersLang> MCVersLang { get; set; }

        public virtual ObjectType ObjectType { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ServerGroup> ServerGroup { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<SGMember> SGMember { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ViewMember> ViewMember { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<SExRight> SExRight { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<timezone> timezone { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Views> Views { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ViewServerObject> ViewServerObject { get; set; }
    }
}
