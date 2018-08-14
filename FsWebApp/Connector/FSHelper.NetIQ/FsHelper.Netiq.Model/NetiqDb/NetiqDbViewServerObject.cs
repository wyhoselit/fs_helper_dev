using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FsHelper.Netiq.Model
{
    [Table("ViewServerObject")]
    public class NetiqViewServerObject
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ViewID { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int SrvObjID { get; set; }

        public int MachObjID { get; set; }
        public int IconID { get; set; }
        public int? ModificationTime { get; set; }
        public int Status { get; set; }
        //public virtual object Object { get; set; }
        //public virtual Views Views { get; set; }
    }
}