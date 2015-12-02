using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper.Repository.Model;

namespace FSHelper.Nagios.Model
{
    using System.IO;

    using Foreshow.Helper;
    using Foreshow.Helper.Windows;

    using log4net;

    public class NagiosConfiguration
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private string _cacheFolder = String.Empty;
        private string _cacheFileName = String.Empty;
        public MySqlDbSetting DbSetting { get; set; }

        public NagiosConfiguration(
            string mysqlServer,
            int port,
            string mysqlDatabase,
            string username,
            string password
            )
        {
            DbSetting = new MySqlDbSetting
            {
                Server = mysqlServer,
                Database = mysqlDatabase,
                UserName = username,
                Password = password,
                Port = port
            };
            CacheDatabaseTime = TimeSpan.FromMinutes(3);
            _cacheFolder = Path.Combine(Assembly.GetExecutingAssembly().Location.GetFolder(), ".Cache");
            _cacheFileName = "Nagios";
        }

        public TimeSpan CacheDatabaseTime { get; set; }

        public string CacheFolder
        {
            get
            {
                try
                {
                    _cacheFolder = Path.GetFullPath(_cacheFolder);

                    if (!Directory.Exists(_cacheFolder))
                    {
                        Directory.CreateDirectory(_cacheFolder);
                    }
                    if (Directory.Exists(_cacheFolder))
                    {
                        return _cacheFolder;
                    }
                }
                catch (Exception exp)
                {
                   Logger.Error("CreateCacheFolder Error".Add(
                       exp.Message
                       ),exp);
                }

                return Path.GetTempPath(); 
            }
            set
            {
                _cacheFolder = value;
            }
        }

        public string CacheFileName
        {
            get
            {
                return _cacheFileName;
            }
            set
            {
                _cacheFileName = value;
            }
        }

        public virtual string NagiosCachePath
        {
            get
            {
                return Path.Combine(CacheFolder, 
                    "{0}-{1}-{2}-{3}.db".FormatString(
                    _cacheFileName,
                    DbSetting.Server,
                    DbSetting.Port,
                    DbSetting.Database) );
            }
        }

    }
}
