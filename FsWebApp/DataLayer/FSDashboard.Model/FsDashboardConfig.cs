using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsDashboard.Model
{
    using System.ComponentModel.DataAnnotations;

    public class FsDashboardConfig
    {
        [Key]
        public int Id { get; set; }

        public string Name { get; set; }

        public string Value { get; set; }

        public DateTime UpdateOn { get; set; }
    }
}
