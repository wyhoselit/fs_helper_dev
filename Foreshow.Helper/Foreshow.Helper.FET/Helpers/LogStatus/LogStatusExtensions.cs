using System;
using System.Collections.Generic;
using System.Linq;
using AutoMapper;
using Foreshow.Helper.FET.Model;

namespace Foreshow.Helper.FET.Helpers
{
    public static class LogStatusExtensions
    {
        public static LogStatusNodes ToLogStatusNodes(this IEnumerable<LogStatusNode> listNodes)
        {
            var logStatusNodes = new LogStatusNodes();

            logStatusNodes.AddRange(
                listNodes
                );
            return logStatusNodes;
        }

        public static LogStatusNodes Filter(this LogStatusNodes nodeList, LogStatusFilter filter)
        {
            if (!filter.Id.IsEmpty())
            {
                filter.Ids.AddRange(
                    filter.Id.Split(filter.SplitBy)
                    );
            }
            if (!filter.HostName.IsEmpty())
            {
                filter.HostNames.AddRange(
                    filter.HostName.Split(filter.SplitBy)
                    );
            }
            if (!filter.LogType.IsEmpty())
            {
                filter.LogTypes.AddRange(
                    filter.LogType.Split(filter.SplitBy)
                    );
            }
            return nodeList
                .Where(n =>
                    (!filter.Ids.Any() ||
                     filter.Ids.Any(f => n.Id.Contains(f))) &&
                    (!filter.LogTypes.Any() ||
                      filter.LogTypes.Any(f => n.LogType.Contains(f))) &&
                    (filter.NetworkType.IsEmpty() ||
                     (n.NetworkType ?? string.Empty).ToLower().Contains((filter.NetworkType ?? string.Empty).ToLower())) &&
                    (!filter.HostNames.Any() ||
                     filter.HostNames.Any(f => n.HostName.Contains(f))) &&
                    (filter.Description.IsEmpty() ||
                     (n.Description ?? string.Empty).ToLower().Contains((filter.Description ?? string.Empty).ToLower())) &&
                    (filter.Description2.IsEmpty() ||
                     (n.Description2 ?? string.Empty).ToLower()
                         .Contains((filter.Description2 ?? string.Empty).ToLower())) &&
                    (!filter.StartTime.HasValue || (n.StartTime >= filter.StartTime)) &&
                    (!filter.EndTime.HasValue || (n.EndTime <= filter.EndTime)) &&
                    (filter.Status.IsEmpty() ||
                     (n.Status ?? string.Empty).ToLower().Contains((filter.Status ?? string.Empty).ToLower()))
                ).ToList()
                .ToLogStatusNodes();
        }

        public static LogStatusNode ToLogStatusNode(this LogStatusRawFormat rawFormat)
        {
            DateTime? endTime = null;

            if (!rawFormat.EndTime.IsEmpty())
            {
                endTime = rawFormat.EndTime.Convert<DateTime>();
            }
            return new LogStatusNode
            {
                Id = rawFormat.ID,
                LogType = rawFormat.LogType,
                NetworkType = rawFormat.NetworkType,
                HostName = rawFormat.HostName,
                Description = rawFormat.Description,
                StartTime = rawFormat.StartTime.Convert<DateTime>(),
                EndTime = endTime,
                Description2 = rawFormat.Description2,
                Status = rawFormat.Status
            };
        }

        public static LogStatusNodes ToLogStatusNode(this List<LogStatusRawFormat> rawList)
        {
            return rawList.Select(raw => raw.ToLogStatusNode()).ToLogStatusNodes();
        }

        public static T ToLogStatusNode<T>(this IEnumerable<LogStatusRawFormat> rawFormat)
        {
            return Mapper.Map<List<LogStatusRawFormat>, T>(rawFormat.ToList());
        }
    }
}