using System.Collections.Generic;

namespace FsWeb.Models
{
    public class FsMenu
    {
        public string Category { get; set; }
        public string Name { get; set; }
        public string CssIcon { get; set; }
        public string Url { get; set; }
        public int Order { get; set; }
        public bool Active { get; set; } = true;
        public string Auth { get; set; }
        public List<FsMenu> Menu { get; set; }
    }
}