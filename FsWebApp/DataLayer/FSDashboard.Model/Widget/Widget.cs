using System;
using System.Collections.Generic;
using FsDashboard.Model.ViewModel;

namespace FsDashboard.Model.Widget
{
    [Serializable]
    public class Widget
    {
        public int WidgetId { get; set; }
        public List<string> Labels { get; set; }
        public string Label { get; set; }
        public string Name { get; set; }
        public WidgetType Type { get; set; }
        public List<WidgetFilter> Filters { get; set; }
        public ApiRequestConfig Config { get; set; }
    }
}