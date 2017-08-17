using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FsHelper.Netiq.Model
{
    [Table("VirtualKS")]
    public class NetiqDbVirtualKS
    {
        //[SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        //public VirtualKS()
        //{
        //    //KS = new HashSet<K>();
        //    //ObjectTypes = new HashSet<ObjectType>();
        //}

        [Key]
        public int VirtualKSID { get; set; }

        [Required]
        [StringLength(256)]
        public string Name { get; set; }

        public int? ParentVKSID { get; set; }
        //public int VersID { get; set; }
        //public int LangID { get; set; }
        //public int Status { get; set; }
        //public int Platform { get; set; }
        //public int CreateTime { get; set; }

        //[Required]
        //[MaxLength(85)]
        //public byte[] CreateUserID { get; set; }

        [StringLength(255)]
        public string Comment { get; set; }
    }
}