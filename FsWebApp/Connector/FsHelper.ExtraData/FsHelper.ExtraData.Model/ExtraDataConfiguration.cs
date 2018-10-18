using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsHelper.ExtraData.Model
{
    public class ExtraDataConfiguration
    {
        public List<string> ExtraUrls { get; set; } = new List<string>();
        public List<string> ExtraLocalFiles { get; set; } = new List<string>();
    }
}
