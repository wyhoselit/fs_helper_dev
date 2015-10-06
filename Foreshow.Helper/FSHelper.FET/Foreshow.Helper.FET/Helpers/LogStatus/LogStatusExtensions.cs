#region

using System;
using System.Collections.Generic;
using System.Linq;
using AutoMapper;
using Foreshow.Helper.FET.Model;

#endregion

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
            if (!filter.Id.IsEmpty() && !filter.Id.Trim().IsEmpty())
            {
                filter.Ids.AddRange(
                    filter.Id.Trim().Split(filter.SplitBy)
                    );
            }
            if (!filter.HostName.IsEmpty() && !filter.HostName.Trim().IsEmpty())
            {
                filter.HostNames.AddRange(
                    filter.HostName.Trim().Split(filter.SplitBy)
                    );
            }
            if (!filter.LogType.IsEmpty() && !filter.LogType.Trim().IsEmpty())
            {
                filter.LogTypes.AddRange(
                    filter.LogType.Trim().Split(filter.SplitBy)
                    );
            }
            if (!filter.Description2.IsEmpty() && !filter.Description2.Trim().IsEmpty())
            {
                filter.Description2s.AddRange(
                    filter.Description2.Trim().Split(filter.SplitBy)
                    );
            }
            return nodeList
                .Where(n =>
                    (!filter.Ids.Any() ||
                     filter.Ids.Any(f => n.Id.Contains(f, StringComparison.OrdinalIgnoreCase))) &&
                    (!filter.LogTypes.Any() ||
                     filter.LogTypes.Any(f => n.LogType.Contains(f, StringComparison.OrdinalIgnoreCase))) &&
                    (filter.NetworkType.IsEmpty() ||
                     (n.NetworkType ?? string.Empty).ToLower().Contains((filter.NetworkType ?? string.Empty).ToLower())) &&
                    (!filter.HostNames.Any() ||
                     filter.HostNames.Any(f => n.HostName.Contains(f, StringComparison.OrdinalIgnoreCase))) &&
                    (filter.Description.IsEmpty() ||
                     (n.Description ?? string.Empty).ToLower().Contains((filter.Description ?? string.Empty).ToLower())) &&
                    (!filter.Description2s.Any() ||
                     filter.Description2s.Any(f => n.Description2.Contains(f, StringComparison.OrdinalIgnoreCase))) &&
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