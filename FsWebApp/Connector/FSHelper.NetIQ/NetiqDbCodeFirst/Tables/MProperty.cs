namespace NetiqDbCodeFirst
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MProperty")]
    public partial class MProperty
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public MProperty()
        {
            MPropertyValueBinaries = new HashSet<MPropertyValueBinary>();
            MPropertyValueDatetimes = new HashSet<MPropertyValueDatetime>();
            MPropertyValueFloats = new HashSet<MPropertyValueFloat>();
            MPropertyValueInts = new HashSet<MPropertyValueInt>();
            MPropertyValueStrings = new HashSet<MPropertyValueString>();
            MPropertyValueTexts = new HashSet<MPropertyValueText>();
        }

        [Key]
        public Guid PropID { get; set; }

        [Required]
        [StringLength(40)]
        public string PropUName { get; set; }

        [Required]
        [StringLength(40)]
        public string PropName { get; set; }

        [StringLength(200)]
        public string PropDesc { get; set; }

        public int PropEntityType { get; set; }

        public int PropValueType { get; set; }

        public int Status { get; set; }

        [StringLength(2500)]
        public string PropValidation { get; set; }

        public DateTime? ModTime { get; set; }

        [Column(TypeName = "timestamp")]
        [MaxLength(8)]
        [Timestamp]
        public byte[] RowStamp { get; set; }

        public int? Reserved1 { get; set; }

        [StringLength(300)]
        public string Reserved2 { get; set; }

        public virtual MPropertyEntityType MPropertyEntityType { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MPropertyValueBinary> MPropertyValueBinaries { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MPropertyValueDatetime> MPropertyValueDatetimes { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MPropertyValueFloat> MPropertyValueFloats { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MPropertyValueInt> MPropertyValueInts { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MPropertyValueString> MPropertyValueStrings { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<MPropertyValueText> MPropertyValueTexts { get; set; }

        public virtual MPropertyValueType MPropertyValueType { get; set; }
    }
}
