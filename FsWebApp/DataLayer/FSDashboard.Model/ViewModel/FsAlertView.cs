using System;
using Foreshow.Helper;

namespace FsDashboard.Model.ViewModel
{
    [Serializable]
    public class FsAlertView : FsDashboardView
    {
        public string AlertStringName { get; set; }
        public string AlertStringDescription { get; set; }
        //public string Owner { get; set; }
        public double? ResolutionState { get; set; } = -1;
        public string ResolutionStateDesc { get; set; } = string.Empty;

        /// <summary>
        ///     Gets or sets the alert state color.
        /// </summary>
        public string ResolutionStateColor { get; set; } = string.Empty;

        public int Priority { get; set; }
        public double Severity { get; set; }
        public string SeverityDesc { get; set; }
        public int RepeatCount { get; set; } = 0;
        public string ResolvedBy { get; set; }
        public DateTime? TimeRaised { get; set; }

        public string TimeRaisedAge
        {
            get
            {
                if (TimeRaised == null) return string.Empty;
                return TimeRaised.Value.ToRelativeShortString();
            }
        }

        public DateTime TimeAdded { get; set; }
        public string TimeAddedAge => TimeAdded.ToRelativeShortString();
        public DateTime LastModified { get; set; }
        public string LastModifiedAge => LastModified.ToRelativeShortString();
        public string LastModifiedBy { get; set; }
        public DateTime? TimeResolved { get; set; }

        public string TimeResolvedAge
            => (TimeResolved.HasValue) ? TimeResolved.Value.ToRelativeShortString() : string.Empty;

        public DateTime TimeResolutionStateLastModified { get; set; }
        public string TimeResolutionStateLastModifiedAge => TimeResolutionStateLastModified.ToRelativeShortString();
    }
}