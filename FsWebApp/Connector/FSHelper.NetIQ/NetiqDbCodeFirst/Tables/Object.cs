namespace NetiqDbCodeFirst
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
            JobObjects = new HashSet<JobObject>();
            JobObjects1 = new HashSet<JobObject>();
            KPWs = new HashSet<KPW>();
            MCVersLangs = new HashSet<MCVersLang>();
            SExRights = new HashSet<SExRight>();
            timezones = new HashSet<timezone>();
            ViewHierarchies = new HashSet<ViewHierarchy>();
            Views = new HashSet<View>();
            ViewServerObjects = new HashSet<ViewServerObject>();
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

        public byte? QDW_Flag { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public int IsValid { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public int IsMachine { get; set; }

        public int? LinkID { get; set; }

        public int? ProxyMachineObjID { get; set; }

        public int? ParentObjID { get; set; }

        public int? FCObjID { get; set; }

        public int? ParentFCObjID { get; set; }

        public int? RootDeviceObjID { get; set; }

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
        public virtual ICollection<JobObject> JobObjects { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<JobObject> JobObjects1 { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<KPW> KPWs { get; set; }

        public virtual machineinfo machineinfo { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MCVersLang> MCVersLangs { get; set; }

        public virtual ObjectType ObjectType { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<SExRight> SExRights { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<timezone> timezones { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ViewHierarchy> ViewHierarchies { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<View> Views { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ViewServerObject> ViewServerObjects { get; set; }
    }
}
