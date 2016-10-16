using System;
using System.ComponentModel.DataAnnotations;

namespace FsDashboard.Model
{
    public class FsDashboardConfig
    {
        [Key]
        public int Id { get; set; }

        public string Name { get; set; }
        public string Value { get; set; }
        public DateTime UpdateOn { get; set; }
    }
}