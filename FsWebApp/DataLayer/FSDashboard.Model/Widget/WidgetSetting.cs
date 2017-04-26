using System;
using System.ComponentModel.DataAnnotations;

namespace FsDashboard.Model.Widget
{
    [Serializable]
    public class WidgetSetting
    {
        [Key]
        public int WidgetId { get; set; }

        public string Label { get; set; }
        public string Name { get; set; }
        public string WidgetType { get; set; }
        public string WidgetFilters { get; set; }
        public string ApiConfig { get; set; }
        public string CreateBy { get; set; }
        public DateTime ModificationTime { get; set; }
    }
}