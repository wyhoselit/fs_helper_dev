using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsWeb.Models
{
    using System.ComponentModel.DataAnnotations;

    public class Log4netDebug
    {
        [Key]
        public int Id { get; set; }

        public DateTime CurrentDateTime { get; set; }

        public string Level { get; set; }

        public string Logger { get; set; }

        public string Message { get; set; }

    }
}
