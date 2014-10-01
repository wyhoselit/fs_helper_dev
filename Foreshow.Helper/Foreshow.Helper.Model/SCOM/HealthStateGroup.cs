using System.Collections.Generic;
namespace Foreshow.Helper.Model.SCOM
{
    public class HealthStateGroup
    {
        public int intHealthState { get; set; }

        public string HealthState { get; set; }

        public int Count { get; set; }

        public List<HealthStateView> HealtStateViews { get; set; }

        private List<HealthStateView> _healthStateViews;

        public List<HealthStateView> HealthStateViews
        {
            get { return _healthStateViews; }
            set { _healthStateViews = value; }
        }
        
    }
}