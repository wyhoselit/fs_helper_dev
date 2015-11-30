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

    using Foreshow.Helper;

    public class SqLiteConfiguration :DbConfiguration
    {
        private string _dbPath;

        public SqLiteConfiguration()
        {
            //http://stackoverflow.com/questions/20460357/problems-using-entity-framework-6-and-sqlite
            SetProviderFactory("System.Data.SQLite", SQLiteFactory.Instance);
            SetProviderFactory("System.Data.SQLite.EF6", SQLiteProviderFactory.Instance);
            SetProviderServices("System.Data.SQLite", (DbProviderServices)SQLiteProviderFactory.Instance.GetService(typeof(DbProviderServices)));

        }
        public TimeSpan CacheMemoryTimeSpan { get; set; }

        public TimeSpan CacheDbTimeSpan { get; set; }
        public SqLiteConfiguration(string dbPath)
        {
            DbPath = dbPath;
            CacheMemoryTimeSpan = TimeSpan.FromMinutes(1);
            CacheDbTimeSpan = TimeSpan.FromMinutes(5);
        }
        public string DbPath {
            get
            {
                if (_dbPath.IsEmpty())
                {
                    throw new NullReferenceException("DbPath is not setting.");
                }
                try
                {
                    if (!Directory.Exists(_dbPath.GetFolder()))
                    {
                        Directory.CreateDirectory(_dbPath.GetFolder());
                    }
                    return _dbPath;
                }
                catch (Exception exp)
                {
                    throw exp;
                }
            }
            set
            {
                _dbPath = value;
            } 
        }
    }
}
