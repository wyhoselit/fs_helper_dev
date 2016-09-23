using System.Collections.Generic;

namespace FSHelper.Scom.Model
{
    #region

    using System;

    #endregion

    public class ScomDbTopLevelHostGroupView
    {
        public Guid TopLevelHostId { get; set; }

        public List<string> GroupList { get; set; } = new List<string>();
         
        public string Groups { get; set; }
    }
}