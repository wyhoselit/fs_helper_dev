using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsHelper.Twm.Repository.Model
{
    public class TwmDcmsSetting
    {
        [Key]
        public int Id { get; set; }

        public string DcmsUrl { get; set; }

        public bool Active { get; set; }

        public int NumberOfData { get; set; }

        public DateTime LastGetTime { get; set; }
        
        public int NumberOfRetry { get; set; }

        public string ErrorMessage { get; set; }
    }
}
