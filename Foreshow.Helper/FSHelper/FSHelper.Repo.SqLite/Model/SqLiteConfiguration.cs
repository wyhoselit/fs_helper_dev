namespace FSHelper.Repo.SqLite.Model
{
    #region

    using System;
    using System.IO;
    using System.Reflection;

    using Foreshow.Helper;

    using log4net;

    #endregion

    public class SqLiteConfiguration
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private string _dbPath;

        public TimeSpan CacheMemoryTimeSpan { get; set; }

        public TimeSpan CacheDbTimeSpan { get; set; }

        public SqLiteConfiguration(string dbPath)
        {
            DbPath = dbPath;
            CacheMemoryTimeSpan = TimeSpan.FromSeconds(5);
            CacheDbTimeSpan = TimeSpan.FromMinutes(2);
        }

        public SqLiteConfiguration()
        {
            CacheMemoryTimeSpan = TimeSpan.FromSeconds(5);
            CacheDbTimeSpan = TimeSpan.FromMinutes(2);
        }

        public string DbPath
        {
            get
            {
                if (_dbPath.IsEmpty())
                {
                    Logger.Debug("dbpath is Empty.");
                    return Path.Combine(Path.GetTempPath(), "cache.db");
                }
                try
                {
                    var fullPath = Path.GetFullPath(_dbPath);
                    if (!Directory.Exists(fullPath.GetFolder()))
                    {
                        Directory.CreateDirectory(fullPath.GetFolder());
                    }
                    return fullPath;
                }
                catch (Exception exp)
                {
                    Logger.Error("Get dbPath error.".Add(exp.Message), exp);
                    return Path.Combine(Path.GetTempPath(), "cache.db");
                }
            }
            set
            {
                _dbPath = value;
            }
        }
    }
}