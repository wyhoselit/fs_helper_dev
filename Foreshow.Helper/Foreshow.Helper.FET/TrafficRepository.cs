using System.Linq;
using EntityFramework.BulkInsert.Extensions;
using Foreshow.Helper.FET.Helpers;
using Foreshow.Helper.FET.Model;
using Foreshow.Helper.Model;
using Foreshow.Helper.Repository;
using Foreshow.Helper.Windows;
using System;
using System.Collections.Generic;
using System.IO;

namespace Foreshow.Helper.FET
{
    public class TrafficRepository : RepositoryBase<FETNetwork>, ITrafficRepository
    {
        private readonly LogFileConfiguration _configuration;

        public virtual LogFileConfiguration Configuration
        {
            get { return _configuration; }
        }

        public TrafficRepository()
            : this(new LogFileConfiguration()
                     {
                         LogFolder = "Traffic",
                         LogFormatType = LogFormatType.Traffic
                     })
        {
        }

        public TrafficRepository(LogFileConfiguration configuration)
        {
            if (configuration.IsNull())
            {
                throw new ArgumentNullException("configuration");
            }
            this._configuration = configuration;
        }

        public OperationStatus UpdateTrafficData()
        {
            var opStatus = new OperationStatus { Status = true };

            // Get All Log File from logFileSetting
            //Move to Process Folder
            //MultiTrace? call parse and save;
            // Parse Traffic Data
            //engine.GetTrafficNodes();
            // Save to Repository
            using (DataContext)
            {
                LogFIleManagement();
                //DataContext.TrafficeNotes
                //db.TrafficeNotes.
            }
            //Move to Archive Folder

            return opStatus;
        }

        private OperationStatus LogFIleManagement()
        {
            var opStatus = new OperationStatus { Status = true };
            IFileHelper fileHelper = new FileHelper();

            var currentLogs = fileHelper.GetAllFiles(_configuration.LogFolder, _configuration.LogFileFilter);

            foreach (var currentLog in currentLogs)
            {
                var moveOpStatus = fileHelper.MoveFile(currentLog, _configuration.ProcessFolder);
                if (!moveOpStatus.Status)
                {
                    return moveOpStatus;
                }
                var currentLogFile = currentLog.GetFileName();
                //todo: multitrace
                var parseOpStatus = ParseTrafficLog(Path.Combine(_configuration.ProcessFolder, currentLogFile));
            }

            return opStatus;
        }

        private OperationStatus ParseTrafficLog(string fileName)
        {
            var opStatus = new OperationStatus { Status = true };
            var engine = new NetworkEngine();
            try
            {
                if (!File.Exists(fileName))
                {
                    opStatus.Status = false;
                    opStatus.Message = "{0} not Exists. ".FormatString(fileName);
                    return opStatus;
                }

                using (DataContext)
                {
                    DataContext.BulkInsert( engine.GetTrafficNodes(fileName) );
                    DataContext.SaveChanges();
                }

                IFileHelper fileHelper = new FileHelper();

                var moveFile = fileHelper.MoveFile(fileName, _configuration.BackupFolder);
                if (!moveFile.Status) opStatus = moveFile;

                return opStatus;
            }
            catch (Exception exp)
            {
                return OperationStatus.CreateFromException("Error Parsing File {0} ".FormatString(fileName), exp);
            }
        }

        private OperationStatus SaveTrafficNotes(ICollection<TrafficNode> trafficNodes)
        {
            var opStatus = new OperationStatus { Status = true };
            try
            {
                using (DataContext)
                {
                    var networkNodeId = trafficNodes.Select(n => n.NetworkNodeId);

                    var nodeInDb = DataContext.TrafficeNotes
                        .Where(n => networkNodeId.Contains(n.NetworkNodeId))
                        .ToList(); // single db query;


                    foreach (var trafficNode in trafficNodes)
                    {
                        var isExist = nodeInDb
                                        .SingleOrDefault(n => n.NetworkNodeId == trafficNode.NetworkNodeId);
                        if (isExist.IsNotNull())
                        {
                            //DataContext.TrafficeNotes.ApplyCu
                        }
                    }
                    DataContext.TrafficeNotes.AddRange(trafficNodes);
                    DataContext.SaveChanges();
                }
            }
            catch (Exception exp)
            {
                return OperationStatus.CreateFromException("Error Saving Repository Total:{0} ".FormatString(trafficNodes.Count), exp);
            }
            

            return opStatus;
        }
    }
}