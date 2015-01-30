using System;
using System.Collections.Generic;
using System.Data.Linq;
using System.Linq;
using System.Text;
using Foreshow.Helper.FET.Model;
using Foreshow.Helper.Model;
using Foreshow.Helper.Repository;

namespace Foreshow.Helper.FET.Helpers
{
    public class TrafficDBEngine: RepositoryBase<FETNetwork>
    {

        /* Local DB Version
        private OperationStatus LogFileManagement()
        {
            //Local DB Version.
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
        */

 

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
                            InterfaceInboundPPS =
                                g.Where(v => v.InterfaceInboundPPS >= 0).Sum(x => x.InterfaceInboundPPS) ?? -1,
                            InterfaceOutboundPPS =
                                g.Where(v => v.InterfaceOutboundPPS >= 0).Sum(x => x.InterfaceOutboundPPS) ?? -1,
                            UniversalInboundErrorPDU =
                                g.Where(v => v.InterfaceOutboundPPS >= 0).Sum(x => x.UniversalInboundErrorPDU) ?? -1,
                            UniversalThroughputInboundBPS =
                                g.Where(v => v.UniversalThroughputInboundBPS >= 0)
                                    .Sum(x => x.UniversalThroughputInboundBPS) ?? -1,
                            UniversalThroughputOutboundBPS =
                                g.Where(v => v.UniversalThroughputOutboundBPS >= 0)
                                    .Sum(x => x.UniversalThroughputOutboundBPS) ?? -1,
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
