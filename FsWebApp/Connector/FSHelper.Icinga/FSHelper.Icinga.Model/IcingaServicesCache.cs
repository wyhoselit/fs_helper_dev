using System;

namespace FSHelper.Icinga.Model
{

    #region

    #endregion

    public class IcingaServicesCache
    {
        public DateTime UpdateTime { get; set; }
        public IcingaServiceStateViews IcingaServices { get; set; }
    }
}