using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using Foreshow.Helper;
using FSHelper.Icinga.Model.Helper;
using log4net;
using Newtonsoft.Json;

namespace FSHelper.Icinga.Model
{

    #region

    #endregion

    public class IcingaServicePerformanceView : IcingaServiceStateView
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        [JsonIgnore]
        public virtual List<IcingaPerfValue> PerfValues
        {
            get
            {
                var icingaPerfValueList = new List<IcingaPerfValue>();

                foreach (var perfDic in ServicePerfData.PerfDataToDictionary(MainSplitBy,SubSplitBy))
                {
                    var description = perfDic.Key;
                    var unit = string.Empty;
                    var valNum = 1;
                    if (perfDic.Value.IsEmpty() || perfDic.Value.Contains(":"))
                    {
                        
                        icingaPerfValueList.Add(
                           new IcingaPerfValue(
                               -9999,
                               unit,
                               $"{description}"));

                        continue;
                    }

                    var diffVal = perfDic.Value.Split(SubSplitBy);

                    foreach (var s in diffVal)
                    {
                        if (s.IsEmpty() || s.Contains(":"))
                        {
                            valNum++; //get next;
                            icingaPerfValueList.Add(
                               new IcingaPerfValue(
                                   -9999,
                                   unit,
                                   $"{description}@v{valNum}"));

                            continue;
                        }
                        var pattern = @"^((-?)([\.|\d]+\.?\d*)([Ee][+-]?(\d+))?)\s?(.*?)$";
                        //pattern = @^ (-?)(0 | ([1 - 9][0 - 9] *))(\\.[0 - 9] +)?$
                        var mt = s.RegMatch(pattern);
                        var n = mt.Groups[1].Value;

                        if ((mt.Groups[5].Value).Length > 0)
                        {
                            unit = mt.Groups[5].Value;
                        }

                        //if (!n.Match(@"\d+"))
                        //{

                        //    icingaPerfValueList.Add(
                        //       new IcingaPerfValue(
                        //           -9999,
                        //           unit,
                        //           $"{description}"));

                        //    valNum++; //get next;
                        //    continue;
                        //}
                        if (diffVal.Count() > 1)
                        {
                            icingaPerfValueList.Add(
                                new IcingaPerfValue(
                                    n.TryGetDouble(),
                                    unit,
                                    $"{description}@v{valNum}"));
                        }
                        else
                        {
                            icingaPerfValueList.Add(
                                new IcingaPerfValue(
                                    n.TryGetDouble(),
                                    unit,
                                    $"{description}"));
                        }

                        valNum++;
                    }
                }
                return icingaPerfValueList;
            }
        }

        [JsonIgnore]
        public string MainSplitBy { get; set; } = "&";

        [JsonIgnore]
        public string SubSplitBy { get; set; } = "|";
        
    }
}