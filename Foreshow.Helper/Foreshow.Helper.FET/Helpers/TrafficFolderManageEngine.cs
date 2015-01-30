using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Foreshow.Helper.FET.Model;
using Foreshow.Helper.Windows;
using log4net;

namespace Foreshow.Helper.FET.Helpers
{
    public class TrafficFolderManageEngine
    {
        private readonly ILog Logger = LogManager.GetLogger(typeof(TrafficEngine));
        private readonly LogFileConfiguration _configuration;

        public delegate void Func();

        #region LogFileManagement

        public void LogFolderManagement()
        {
            //TODO :
            Logger.Debug("Call LogFolderManagement");
            CleanBackupFolder();
            var histroyEngine = new TrafficHistoryEngine(_configuration);

            histroyEngine.CleanTrafficHistory();
        }

        #endregion LogFileManagement

        #region SaveTrafficAndBackupManagement


        public void CleanBackupFolder()
        {
            try
            {
                Logger.Debug("Delete older success ");
                IFileHelper fileHelper = new FileHelper();
                //get all history files if creation time is greater delete it.
                var bkFileName = new List<string> { ".success" };
                var bkFiles = fileHelper.GetFilesInfo(_configuration.BackupFolder, bkFileName).ToList();

                var totalSize = bkFiles.Select(s => s.Length).Sum();

                Logger.Info("There are {0} Files with Total {1} sizes in {2}".FormatString(
                            bkFiles.Count(),
                            totalSize.ToDisplayBandwidth("Bytes"),
                            _configuration.BackupFolder
                        ));

                var cleanLists = bkFiles
                    .Where(c => DateTime.Now.Subtract(c.CreationTime) > _configuration.BackupSavePeriod)
                    .Select(s => s.FullName)
                    .ToList();
                Logger.Debug("There are {0} files to delete.".FormatString(cleanLists.Count));
                foreach (var cleanList in cleanLists)
                {
                    File.Delete(cleanList);
                    Logger.Info("Older Backup File: {0} deleted.".FormatString(cleanList));
                }
            }
            catch (Exception exp)
            {
                Logger.Error("Error in CleanBackupFolder.", exp);
            }
        }

        #endregion SaveTrafficAndBackupManagement

        #region InitialTrafficHistoryEngine

        public virtual LogFileConfiguration Configuration
        {
            get { return _configuration; }
        }

        public TrafficFolderManageEngine()
            : this(new LogFileConfiguration()
            {
                LogFolder = "Traffic",
                LogFormatType = LogFormatType.Traffic
            })
        {
        }

        public TrafficFolderManageEngine(LogFileConfiguration configuration)
        {
            if (configuration.IsNull())
            {
                Logger.Error("configuration is null?");
                throw new ArgumentNullException("configuration");
            }
            this._configuration = configuration;
        }

        #endregion InitialTrafficHistoryEngine

    }
}
