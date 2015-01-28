using System.Data.Entity;
using EntityFramework.BulkInsert.Extensions;
using Foreshow.Helper.FET.Helpers;
using Foreshow.Helper.FET.Model;
using Foreshow.Helper.Model;
using Foreshow.Helper.Repository;
using Foreshow.Helper.Windows;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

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
                LogFileManagement();
                //DataContext.TrafficeNotes
                //db.TrafficeNotes.
            //Move to Archive Folder

            return opStatus;
        }

        private OperationStatus LogFileManagement()
        {
            var opStatus = new OperationStatus { Status = true };
            IFileHelper fileHelper = new FileHelper();

            var currentLogs = fileHelper.GetAllFiles(_configuration.LogFolder, _configuration.LogFileFilter);

            foreach (var currentLog in currentLogs)
            {
                // lock processing file
                var lockFile = currentLog + ".lock";
                var moveOpStatus = fileHelper.MoveFile(currentLog, lockFile);
                if (!moveOpStatus.Status)
                {
                    return moveOpStatus;
                }
                //var currentLogFile = currentLog.GetFileName();
                //todo: multitrace
                //http://stackoverflow.com/questions/6126616/is-dbcontext-thread-safe

                var parseOpStatus = ParseTrafficLog(lockFile, DataContext);
            }

            return opStatus;
        }

        private OperationStatus ParseTrafficLog(string fileName, DbContext dbContext)
        {
            var opStatus = new OperationStatus { Status = true };
            var engine = new TrafficEngine();
            try
            {
                if (!File.Exists(fileName))
                {
                    opStatus.Status = false;
                    opStatus.Message = "{0} not Exists. ".FormatString(fileName);
                    return opStatus;
                }

                using (dbContext)
                {
                    //BulkInsertOptions option = new BulkInsertOptions();

                    //error in update; TODO
                    dbContext.BulkInsert(engine.GetTrafficNodes(fileName));
                    dbContext.SaveChanges();

                    // https://github.com/loresoft/EntityFramework.Extended
                    // http://fabzter.com/blog/batch-update-delete-entity-framework
                    // http://stackoverflow.com/questions/19269535/batch-update-using-entityframework-extended
                    ////update all tasks with status of 1 to status of 2
                    //context.Tasks.Update(
                    //    t => t.StatusId == 1,
                    //    t2 => new Task { StatusId = 2 });

                    ////example of using an IQueryable as the filter for the update
                    //var users = context.Users.Where(u => u.FirstName == "firstname");
                    //context.Users.Update(users, u => new User { FirstName = "newfirstname" });
                    //http://stackoverflow.com/questions/12751258/batch-update-delete-ef5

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
                using (var db = DataContext)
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

        public List<TrafficGroupView> GetTrafficGroup()
        {
            try
            {
                using (DataContext)
                {
                    return DataContext.TrafficeNotes
                        .GroupBy(g => g.Group)
                        .Select(g => new TrafficGroupView()
                    {
                        Group = g.Key,
                        InterfaceInboundPPS = g.Sum(x => x.InterfaceInboundPPS),
                        InterfaceOutboundPPS = g.Sum(x => x.InterfaceOutboundPPS),
                        UniversalInboundErrorPDU = g.Sum(x => x.UniversalInboundErrorPDU),
                        UniversalThroughputInboundBPS = g.Sum(x => x.UniversalThroughputInboundBPS),
                        UniversalThroughputOutboundBPS = g.Sum(x => x.UniversalThroughputOutboundBPS),
                        NetworkNodeList = g.Select(s => s.NetworkNodeId).ToList()
                    }).ToList();
                }
            }
            catch (Exception exp)
            {
                OperationStatus.CreateFromException("Error GetTrafficGroup ", exp);
            }
            return null;
        }

        public List<TrafficGroupIDListView> GetTrafficGroupIDList()
        {
            try
            {
                using (DataContext)
                {
                    return DataContext.TrafficeNotes
                        .GroupBy(g => g.GroupId)
                        .Select(g => new TrafficGroupIDListView()
                    {
                        GroupID = g.Key,
                        Count = g.Count(),
                        NetworkNodeList = g.Select(s => s.NetworkNodeId).ToList()
                    }).ToList();
                }
            }
            catch (Exception exp)
            {
                OperationStatus.CreateFromException("Error GetTrafficGroup ", exp);
            }
            return null;

        }
    }
}