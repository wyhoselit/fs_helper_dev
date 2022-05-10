using System;
using System.Collections.Generic;
using System.Linq;
using FSStatusHelper.Helper;
using FSStatusHelper.Model;
using Opc.Ua;
using Status.DataModel.ObjectModel.Common;

namespace FSStatusHelper
{
    public partial class StatusHelper
    {
        public List<StatusObject> GetHistoryData(IEnumerable<StatusObject> historyObjects,
            DateTime? startTime = null,
            DateTime? endTime = null
        )
        {
            var historyData = new List<StatusObject>();
            if (!historyObjects.Any())
            {
                Console.WriteLine("GetHistoryData: No historyObjects defined");
                return historyData;
            }

            endTime = endTime.HasValue ? endTime : DateTime.Now;
            startTime = startTime.HasValue ? startTime : endTime.Value.AddHours(-1);
            List<DataValueCollection> historyDataCollections = null;
            var readRawDetail = new HistoricalReadRawDetails(
                startTime.Value.ToUniversalTime(),
                endTime.Value.ToUniversalTime());
            foreach (var historyObject in historyObjects)
            {
                var sResult = StatusObjectModel.HistoryRead(
                    historyObject.ToNodeLists(),
                    readRawDetail,
                    out historyDataCollections
                );
                if (sResult.IsGood() && historyDataCollections.Any())
                    foreach (var hCollection in historyDataCollections
                    )
                    {
                        foreach (var hValue in hCollection)
                        {
                            historyObject.Datetime = hValue.ServerTimestamp;
                            historyObject.Value = hValue.Value?.ToString();
                            //var  hValue.ServerTimestamp
                            //     hva
                            historyData.Add(historyObject);
                        }
                    }
                   
            }

            return historyData;
        }
    }
}