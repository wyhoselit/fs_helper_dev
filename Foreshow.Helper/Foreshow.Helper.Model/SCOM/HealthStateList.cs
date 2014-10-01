using System.Collections.Generic;
using System.Linq;

namespace Foreshow.Helper.Model.SCOM
{
    public class HealthStateList
    {
        private List<HealthStateView> _healthStateViews;
        private string _name;

        public HealthStateList(string name, List<HealthStateView> healthStateViews)
        {
            _name = name;
            _healthStateViews = healthStateViews;
        }

        public HealthStateList(string name)
        {
            _name = name;
            _healthStateViews = new List<HealthStateView>();
        }
        
        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }
        
        public int Total
        {
            get { return _healthStateViews.Count;  }
        }
        public List<HealthStateView> HealthStateViews
        {
            get { return _healthStateViews; }
            set { _healthStateViews = value; }
        }

        public List<HealthStateView> HealthStateViewsTop(SCOMHealthState healthState, int top = 0)
        {
            var healthStateList = _healthStateViews
                            .Where(s => s.SCOMHealthState == healthState)
                            .OrderByDescending(o => o.StateLastModified)
                            .ToList();
            if (top == 0)
            {
                return healthStateList;
            }
            else
            {
                return healthStateList
                            .Take(top)
                            .ToList();
            }
        }

        public int HealthStateCount(SCOMHealthState healthState)
        {
            var count = 0;
            count = HealthStateViews
                            .Select(s => s.SCOMHealthState == healthState)
                            .Count();

            return count;
        }


        public List<HealthStateGroup> HealthStateGroups
        {
            get
            {
                var healthStateGroups = new List<HealthStateGroup>();

                healthStateGroups = _healthStateViews
                                                                    .GroupBy(g => g.SCOMHealthState)
                                                                    .Select(g => new HealthStateGroup
                                                                    {
                                                                        SCOMHealthState = g.First().SCOMHealthState,
                                                                        Count = g.Count()
                                                                    }
                                                                    )
                                                                    .OrderByDescending(o => o.SCOMHealthState)
                                                                    .ToList();

                return healthStateGroups;
            }
        }
    }
}