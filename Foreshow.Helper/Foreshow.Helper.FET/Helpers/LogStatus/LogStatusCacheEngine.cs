using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper.FET.Model;
using Foreshow.Helper.Model;
using Foreshow.Helper.Windows;
using log4net;

namespace Foreshow.Helper.FET.Helpers
{
    public static class LogStatusCacheEngine
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof(LogStatusCacheEngine));

        public static OperationStatus SaveCacheFile(this LogStatusEngine engine, LogStatusHistory nodeHistory)
        {
            string cacheName = Path.Combine(engine.Configuration.CacheFolder, nodeHistory.FileName);

            return SaveCacheFile(nodeHistory, cacheName);
        }

        private static OperationStatus SaveCacheFile(LogStatusHistory nodeHistory, string fileName)
        {
            var opStatus = new OperationStatus { Status = true };
            IFileHelper fileHelper = new FileHelper();
            try
            {
                if (!nodeHistory.LogStatusNodes.Any())
                {
                    opStatus.Status = false;
                    opStatus.Message = "SaveCacheFile: No LogStatusNodes data. we pass it. ";
                    Logger.Debug(opStatus.Message);
                }
                if (File.Exists(fileName))
                {
                    Logger.Info("SaveCacheFile: {0} cache files already exist and delete it.".FormatString(
                        fileName));
                    fileHelper.DeleteFile(fileName, 3);
                }
                nodeHistory.WriteBinaryFile(fileName);

                Logger.Info("SaveCacheFile: {0} Cache Saved. Info:\n {1} ".FormatString(
                    fileName,
                    nodeHistory.Information
                    ));

                //Logger.Warn("cache File: {0} no found".FormatString(fileName));
                opStatus.Message = "Already save Cache Data.";
                return opStatus;
            }
            catch (Exception exp)
            {
                Logger.Error("SaveCacheFile: Save Cache file error {0} Error.".FormatString(fileName), exp);
                return OperationStatus.CreateFromException("Save Cache file error {0} Error.".FormatString(fileName),
                    exp);
            }
        }

    }
}
