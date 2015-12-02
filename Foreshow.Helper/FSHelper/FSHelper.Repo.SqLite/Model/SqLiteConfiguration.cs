using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FSHelper.Repo.SqLite.Model
{
    using System.Data.Entity;
    using System.Data.Entity.Core.Common;
    using System.Data.SQLite;
    using System.Data.SQLite.EF6;
    using System.IO;
    using System.Reflection;

    using Foreshow.Helper;

    public class SqLiteConfiguration 
    {
        private string _dbPath;

        public TimeSpan CacheMemoryTimeSpan { get; set; }

        public TimeSpan CacheDbTimeSpan { get; set; }
        public SqLiteConfiguration(string dbPath)
        {
            DbPath = dbPath;
            CacheMemoryTimeSpan = TimeSpan.FromMinutes(1);
            CacheDbTimeSpan = TimeSpan.FromMinutes(5);
        }

        public SqLiteConfiguration()
        {
            
        }

        public string DbPath {
            get
            {
                if (_dbPath.IsEmpty())
                {
                    return Path.Combine(Path.GetTempPath() , "cache.db");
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
