namespace FsWeb.Repository
{
    #region

    using System;
    using System.Collections.Generic;
    using System.Linq;

    #endregion

    public partial class WebAppRepository
    {
        public Dictionary<string, string> GetFsDashboardConfig()
        {
            return cacheMemory.GetOrSet(
                () =>
                    {
                        try
                        {
                            return DataContext.FsDashboardConfigs.ToDictionary(k => k.Name, k => k.Value);
                        }
                        catch (Exception)
                        {
                            return new Dictionary<string, string>();
                        }
                    },
                this.GetType().FullName,
                TimeSpan.FromMinutes(1));
        }
    }
}