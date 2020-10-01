using System;
using System.Collections.Generic;
using System.Text;
using FSPSHelper.Helper;

namespace FoglightHelper.Model
{
    public class FoglightTaskData : FoglightItemHostGroup
    {
        public FoglightTaskData()
        {
            
        }

        public FoglightTaskData(FoglightItemHostGroup thisHost)
        {
            this.CopyPropertiesFrom(thisHost);
        }
        public DateTime StartTime { get; set; } //"startTime": "2020-09-14 17:02:19.18",
        //            EndTime = [datetime]$item.properties.endtime  #"endTime": "2020-09-14 17:02:19.18",
        public DateTime EndTime { get; set; }
        
        //            Summary = $item.properties.summary # "summary": "Persist deduplication cache for WIN-VUC6CDRGGLR",
        public string Summary { get; set; }
        //            JobType = $Item.properties.JobType  # "jobType": "PersistDedupeCacheJob",
        public string JobType { get; set; }
        //            Status = $item.properties.status # "status": "Succeeded",
        public string Status { get; set; }
        //# "workUnit": "none",
        public string WorkUnit { get; set; }
        //# "searchEndTime": "2020-09-14 23:51:16.705",
        public DateTime SearchEndTime { get; set; }
        //# "totalWork": "0.0",
        public double TotalWork { get; set; }
        //# "jobId": "f31f80dc-60d2-4ff7-89cb-0fccc3fc2a19",
        public string JobId { get; set; }
        //# "core": {
        //#     "uniqueId": "6007288b-5005-4df8-9680-e308a1f94565",
        //#     "name": "WIN-VUC6CDRGGLR"
        //# },
        public string CoreUniqueId { get; set; }
        public string CoreName { get; set; }
        //# "searchBeginTime": "2020-09-14 00:00:00.0",
        public DateTime SearchBeginTime { get; set; }
        //# "uniqueId": "/anonymous/aad279a7-4288-491d-b275-07a9001256d4",
        //# "elapsedTime": "0.0"
        public double ElapsedTime { get; set; }
    }
}
