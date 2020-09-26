using System;
using System.Collections.Generic;
using FSPSHelper.Helper;

namespace FoglightHelper.Model
{
    /*
     * https://support.quest.com/technical-documents/foglight/5.9.7/rest-api-reference-guide/4#428426
     * The following is the complete format of request body:
JSON:
{
"includes":[{"ids":["ca83d1a2-f04b-483d-b224-055967777e72"],"observationName":"utilization"},
{"ids":["f58f36ef-88ef-4264-9b8a-91df79fd37e9"],
"observationName":"utilization"},
{"ids":["f3df86e1-0718-4ccf-ae05-c25414b53db9",
"7910afd1-0247-4309-bae4-05f9419ab719",
"4ed2b409-cf18-4c14-a6ab-fdc19cff006e"],
"observationName":"percentMemory"}],
"startTime":1477984060722,
"endTime":1477987660722,
"granularity":3600000,
"numberOfValue":1,
"retrievalType":"AGGREGATE_AND_LAST"
}
 
     */
    public class FoglightQueryFilter
    {
        public List<FoglightInclude> includes { get; set; } = new List<FoglightInclude>();
        public double startTime { get; set; }
        public double endTime { get; set; } = DateTime.Now.DateTimeToUnixTimeMilliseconds();

        public int granularity { get; set; } = 0;
        public int numberOfValue { get; set; } = 1;

        public string retrievalType { get; set; } = "AGGREGATE_AND_LAST";
        /*
         * RAW: Retrieve the raw data of an observation based on the time range.
            AGGREGATE: Retrieve the aggregate data of an observation based on the time range.
            AGGREGATE_AND_LAST: Retrieve the aggregate and last data of an observation based on the time range.
            LAST_N: Retrieve the last N data of the observation based on the time range. If retrievalType is set to LAST_N, you need configure the value of numberOfValue that defines the letter N of LAST_N.
         */
    }

    public class FoglightInclude
    {
        public List<string> ids { get; set; } = new List<string>();
        public string observationName { get; set; }
    }
}