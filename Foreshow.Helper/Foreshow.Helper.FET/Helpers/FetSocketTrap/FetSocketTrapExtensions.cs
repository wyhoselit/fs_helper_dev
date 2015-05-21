#region

using System;
using System.Collections.Generic;
using System.Linq;
using Foreshow.Helper.FET.Model;
using log4net;

#endregion

namespace Foreshow.Helper.FET.Helpers
{
    public static class FetSocketTrapExtensions
    {
        private static readonly ILog Logger = LogManager.GetLogger(typeof (FetSocketTrapExtensions));

        public static FetSocketTraps ToFetSocketTraps(this IEnumerable<FetSocketTrap> listTraps)
        {
            var fetSocketTraps = new FetSocketTraps();

            fetSocketTraps.AddRange(
                listTraps
                );
            return fetSocketTraps;
        }

        public static FetSocketTraps Filter(this IEnumerable<FetSocketTrap> trapsList, FetSocketTrapFilter filter)
        {
            try
            {
                if (filter.IsEmpty())
                {
                    Logger.Debug("Filter: No Filter return All.");
                    //no filter Return all.
                    return trapsList.ToFetSocketTraps();
                }

                if (!filter.Node.IsEmpty() && !filter.Node.Trim().IsEmpty())
                {
                    filter.Nodes.AddRange(
                        filter.Node.Trim().Split(filter.SplitBy)
                        );
                }
                if (!filter.AlertGroup.IsEmpty() && !filter.AlertGroup.Trim().IsEmpty())
                {
                    filter.AlertGroups.AddRange(
                        filter.AlertGroup.Trim().Split(filter.SplitBy)
                        );
                }
                if (!filter.AlertKey.IsEmpty() && !filter.AlertKey.Trim().IsEmpty())
                {
                    filter.AlertKeys.AddRange(
                        filter.AlertKey.Trim().Split(filter.SplitBy)
                        );
                }
                if (!filter.TrapName.IsEmpty() && !filter.TrapName.Trim().IsEmpty())
                {
                    filter.TrapNames.AddRange(
                        filter.TrapName.Trim().Split(filter.SplitBy)
                        );
                }
                if (!filter.Severity.IsEmpty() && !filter.Severity.Trim().IsEmpty())
                {
                    //http://stackoverflow.com/questions/911717/split-string-convert-tolistint-in-one-line
                    filter.Severities.AddRange(
                        filter.Severity.Trim().Split(filter.SplitBy)
                            .Select(int.Parse).ToList()
                        );
                }
                //if add also update filter empty.
                return trapsList
                    .Where(t =>
                        (!filter.Nodes.Any()
                         || filter.Nodes.Any(f => t.Node.Contains(f, StringComparison.OrdinalIgnoreCase))) &&
                        (!filter.AlertGroups.Any()
                         || filter.AlertGroups.Any(f => t.AlertGroup.Contains(f, StringComparison.OrdinalIgnoreCase))) &&
                        (!filter.AlertKeys.Any()
                         || filter.AlertKeys.Any(f => t.AlertKey.Contains(f, StringComparison.OrdinalIgnoreCase))) &&
                        (!filter.TrapNames.Any()
                         || filter.TrapNames.Any(f => t.TrapName.Contains(f, StringComparison.OrdinalIgnoreCase))) &&
                        (!filter.Severities.Any()
                         || filter.Severities.Contains(t.Severity)) &&
                        (!filter.SeverityRange.IsNotNull()
                         || filter.SeverityRange.Includes(t.Severity)) &&
                        (filter.Initial.IsEmpty() ||
                         (t.Initial ?? string.Empty).ToLower().Contains((filter.Initial ?? string.Empty).ToLower())) &&
                        (filter.Identifier.IsEmpty() ||
                         (t.Identifier ?? string.Empty).ToLower()
                             .Contains((filter.Identifier ?? string.Empty).ToLower())) &&
                        (filter.Summary.IsEmpty() ||
                         (t.Summary ?? string.Empty).ToLower().Contains((filter.Summary ?? string.Empty).ToLower())) &&
                        (filter.LastOccurrenceRange.IsNull() ||
                         (filter.LastOccurrenceRange.ToTimeRange()
                             .HasInside(t.LastOccurrence.Value))) &&
                        (filter.TimeStampRange.IsNull() ||
                         (filter.TimeStampRange.ToTimeRange().HasInside(t.TimeStamp)))
                    )
                    .ToList()
                    .ToFetSocketTraps();
            }
            catch (Exception exp)
            {
                Logger.Error("Filter: FetSocketTraps Filter Error", exp);
                return new FetSocketTraps();
            }
        }

        public static FetSocketTraps GetFetSocketTraps(this FetSocketTraps fetSocketTraps)
        {
            return fetSocketTraps.GetFetSocketTraps(new FetSocketTrapFilter());
        }

        public static FetSocketTraps GetFetSocketTraps(this FetSocketTraps fetSocketTraps,
            FetSocketTrapFilter filter)
        {
            return fetSocketTraps.Filter(filter);
        }
    }
}