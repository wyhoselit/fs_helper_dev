using Foreshow.Helper.Repository.Entity;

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

        

        public SqLiteConfiguration()
            :this(new DbContextScopeFactory(), new AmbientDbContextLocator(),"")
        {}

        public SqLiteConfiguration(string dbPath)
            : this(new DbContextScopeFactory(), new AmbientDbContextLocator(), dbPath)
        {
        }

        public SqLiteConfiguration(IDbContextScopeFactory dbContextScopeFactory, IAmbientDbContextLocator ambientDbContextLocator, string dbPath)
        {
            if (dbContextScopeFactory == null)
            {
                Logger.Error("dbContextScopeFactory is null");
                throw new ArgumentNullException("dbContextScopeFactory");
            }
            if (ambientDbContextLocator == null)
            {
                Logger.Error("ambientDbContextLocator is null");
                throw new ArgumentNullException("ambientDbContextLocator");
            }
            DbContextScopeFactory = dbContextScopeFactory;
            AmbientDbContextLocator = ambientDbContextLocator;

            DbPath = dbPath;
            CacheMemoryTimeSpan = TimeSpan.FromSeconds(5);
            CacheDbTimeSpan = TimeSpan.FromMinutes(2);
        }
        public IDbContextScopeFactory DbContextScopeFactory { get; }
        public IAmbientDbContextLocator AmbientDbContextLocator { get; }

        public string DbPath
        {
            get
            {
                if (_dbPath.IsEmpty())
                {
                    var tempPath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}_cache.db");
                    Logger.Debug($"DbPath is Empty. Return:{tempPath}");
                    return tempPath;
                }
                try
                {
                    var fullPath = Path.GetFullPath(_dbPath);
                    if (!Directory.Exists(fullPath.GetFolder()))
                    {
                        Directory.CreateDirectory(fullPath.GetFolder());
                    }
                    Logger.Debug($"DbPath @:{fullPath}");
                    return fullPath;
                }
                catch (Exception exp)
                {
                    var tempPath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}_cache.db");
                    Logger.Error($"Get dbPath error: {exp.Message} return {tempPath}", exp);
                    return tempPath;
                }
            }
            set
            {
                _dbPath = value;
            }
        }
    }
}