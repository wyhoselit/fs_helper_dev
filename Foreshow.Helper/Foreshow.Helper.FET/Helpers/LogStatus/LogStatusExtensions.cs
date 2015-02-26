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
        public static List<LogStatusNode> Filter(this List<LogStatusNode> nodeList, LogStatusFilter filter)
        {
            return nodeList
                .Where(n =>
                    (filter.ID.IsEmpty() ||
                     (n.Id ?? string.Empty).ToLower().Contains((filter.ID ?? string.Empty).ToLower())) &&
                    (filter.LogType.IsEmpty() ||
                     (n.LogType ?? string.Empty).ToLower().Contains((filter.LogType ?? string.Empty).ToLower())) &&
                    (filter.NetworkType.IsEmpty() ||
                     (n.NetworkType ?? string.Empty).ToLower().Contains((filter.NetworkType ?? string.Empty).ToLower())) &&
                    (filter.HostName.IsEmpty() ||
                     (n.HostName ?? string.Empty).ToLower().Contains((filter.HostName ?? string.Empty).ToLower())) &&
                    (filter.Description.IsEmpty() ||
                     (n.Description ?? string.Empty).ToLower().Contains((filter.Description ?? string.Empty).ToLower())) &&
                    (filter.Description2.IsEmpty() ||
                     (n.Description2 ?? string.Empty).ToLower()
                         .Contains((filter.Description2 ?? string.Empty).ToLower())) &&
                    (filter.StartTime.IsNull() || (n.StartTime >= filter.StartTime)) &&
                    (filter.EndTime.IsNull() || (n.EndTime <= filter.EndTime)) &&
                    (filter.Status.IsEmpty() ||
                     (n.Status ?? string.Empty).ToLower().Contains((filter.Status ?? string.Empty).ToLower()))
                ).ToList();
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