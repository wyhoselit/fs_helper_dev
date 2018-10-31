using System.Collections.Generic;
using System.Linq;

namespace FsHelper.ExtraData.Model
{
    public class ExtraDataConfiguration
    {
        public List<string> ExtraUrls { get; set; } = new List<string>();
        public List<string> ExtraLocalFiles { get; set; } = new List<string>();

        public bool IsComplete
            => (ExtraUrls.Any() || ExtraLocalFiles.Any());
    }
}