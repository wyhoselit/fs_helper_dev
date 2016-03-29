namespace FSHelper.Scom.Model
{
    #region

    using System.Collections.Generic;

    #endregion

    public class ScomDbPerformanceDataLastDataView
    {
        public ScomDbPerformanceDataLastDataView()
        {
            RuleView = new ScomDbFnRuleView();

            EntityGenericView = new ScomDbManagedEntityGenericView();
            PerformanceCounterView = new ScomDbPerformanceCounterView();
            PerformanceDataInsertView = new ScomDbPerformanceDataInsertView();
            BasemanagedEntity = new ScomDbBaseManagedEntity();
            TopLevelHostEntity = new ScomDbBaseManagedEntity();
            RelationshipGenericViews = new List<ScomDbRelationshipGenericView>();
        }

        public ScomDbFnRuleView RuleView { get; set; }

        public ScomDbManagedEntityGenericView EntityGenericView { get; set; }

        public ScomDbPerformanceCounterView PerformanceCounterView { get; set; }

        public ScomDbPerformanceDataInsertView PerformanceDataInsertView { get; set; }

        public ScomDbBaseManagedEntity BasemanagedEntity { get; set; }

        public ScomDbBaseManagedEntity TopLevelHostEntity { get; set; }

        public List<ScomDbRelationshipGenericView> RelationshipGenericViews { get; set; }
    }
}