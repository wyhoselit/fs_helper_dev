using System;
using System.Collections.Generic;
using System.Dynamic;
using CefSharp;
using FSPSHelper.Helper;
using FsWebMonitor.Model;

namespace FSWebMonitor
{
    public partial class FsWebHelper
    {
        

        public ApdexAnalysis GetApdex(string url,
            double slaInms = 2000,
            int sample = 6,
            int tooLow = 100,
            string username = "",
            string password = "")
        {
            return GetApdex(url, new
            {
                slaInms, sample, tooLow, username, password
            });
        }

        public ApdexAnalysis GetApdex(string url,
            object setting = null)
        {
            var thisSetting = setting.ToJObject();
            var slaInms = thisSetting.GetJToken("slaInMs")?.ToObject<int>() ?? 2000;
            var sample = thisSetting.GetJToken("sample")?.ToObject<int>() ?? 6;
            var tooLow = thisSetting.GetJToken("tooLow")?.ToObject<int>() ?? 6;
            thisSetting.Remove("password");
            var apdexAnalysis = new ApdexAnalysis
            {
                Url = url,
                SlaInms = slaInms,
                TooLow = tooLow,
                Sample = sample,
                Setting = thisSetting
                
            };
            for (var i = 0; i < sample; i++)
            {
                var nta = GetNTA(url, setting);
                
                if (nta.Success)
                {
                    if (nta.PageLoadTime < tooLow)
                    {
                        apdexAnalysis.FrustratedCount++;
                        nta.FrustratedCount++;
                    }
                    else
                    {
                        if (nta.PageLoadTime <= slaInms)
                        {
                            apdexAnalysis.SatisfiedCount++;
                            nta.SatisfiedCount++;
                        }
                        else if (nta.PageLoadTime > slaInms)
                        {
                            if (nta.PageLoadTime > slaInms * 4)
                            {
                                apdexAnalysis.FrustratedCount++;
                                nta.FrustratedCount++;
                            }
                            else
                            {
                                apdexAnalysis.ToleratingCount++;
                                nta.ToleratingCount++;
                            }
                        }
                    }
                }
                else
                {
                    //not Success && too Low
                    apdexAnalysis.FrustratedCount++;
                    nta.FrustratedCount++;
                }

                nta.Sample = i + 1;
                nta.Apdex = apdexAnalysis.Apdex;
                nta.SLATime = slaInms;
                nta.Url = url;
                nta.Setting = thisSetting;
                nta.NavigationTiming.Raw = null; //remove raw in apdex.
                apdexAnalysis.NavigationTimeAnalyses.Add(nta);
            }

            return apdexAnalysis;
        }
    }
}