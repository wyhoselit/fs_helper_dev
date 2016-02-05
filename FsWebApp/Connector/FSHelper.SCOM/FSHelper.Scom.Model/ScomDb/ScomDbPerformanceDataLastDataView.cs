using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FsHelper.Scom.Model
{
    using FsHelper.Scom.Model;

    public class ScomDbPerformanceDataLastDataView
    {
        public ScomDbPerformanceDataLastDataView()
        {
            RuleView = new ScomDbRuleView();

            EntityGenericView = new ScomDbManagedEntityGenericView();
            PerformanceCounterView= new ScomDbPerformanceCounterView();
            PerformanceDataInsertView = new ScomDbPerformanceDataInsertView();
            BasemanagedEntity = new ScomDbBaseManagedEntity();
            TopLevelHostEntity = new ScomDbBaseManagedEntity();
            RelationshipGenericViews = new List<ScomDbRelationshipGenericView>();
        }

        public ScomDbRuleView RuleView { get; set; }

        public ScomDbManagedEntityGenericView EntityGenericView { get; set; }

        public ScomDbPerformanceCounterView PerformanceCounterView { get; set; }

        public ScomDbPerformanceDataInsertView PerformanceDataInsertView { get; set; }

        public ScomDbBaseManagedEntity BasemanagedEntity { get; set; }

        public ScomDbBaseManagedEntity TopLevelHostEntity { get; set; }

        public List<ScomDbRelationshipGenericView> RelationshipGenericViews { get; set; } 
    }
}
