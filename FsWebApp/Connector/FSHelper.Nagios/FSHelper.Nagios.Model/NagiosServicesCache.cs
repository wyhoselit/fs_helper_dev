namespace FSHelper.Nagios.Model
{
    #region

    using System;

    #endregion

    public class NagiosServicesCache
    {
        public DateTime UpdateTime { get; set; }

        public NagiosServiceStateViews NagiosServices { get; set; }
    }
}