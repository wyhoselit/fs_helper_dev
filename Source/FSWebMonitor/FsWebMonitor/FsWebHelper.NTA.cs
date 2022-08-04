using System;
using System.Collections.Generic;
using System.Dynamic;
using System.IO;
using System.Net;
using CefSharp;
using FSPSHelper.Helper;
using FSPSHelper.Model;
using FsWebMonitor.Model;
using Newtonsoft.Json;

namespace FSWebMonitor
{
    public partial class FsWebHelper
    {
        public object GetNTARaw(string url
            , object setting = null)
        {
            try
            {
                dynamic result = new ExpandoObject();
                result.Success = false;
                result.Url = url;
                //22Jan12 
                result.HttpStatusCode = 0;
                //var thisSetting = setting.ToJObject();
                if (url.IsEmpty())
                {
                    result.Message = $"{url} is empty";
                    return result;
                }

                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls
                                                       | SecurityProtocolType.Tls11
                                                       | SecurityProtocolType.Tls12
                                                       | SecurityProtocolType.Ssl3;

                // Skip validation of SSL/TLS certificate
                ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };

                //try
                //{
                //    //22'0110 16H
                //    //https://stackoverflow.com/questions/10822509/the-request-was-aborted-could-not-create-ssl-tls-secure-channel
                //    //ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3;


                // 22Jan12 08 40x dns error => Exception
                //    //https://stackoverflow.com/questions/2859790/the-request-was-aborted-could-not-create-ssl-tls-secure-channel
                //    ServicePointManager.Expect100Continue = true;

                //    var request = WebRequest.Create(url);
                //    request.Method = "HEAD";

                //    using (var httpstatusCode = request.GetResponse() as HttpWebResponse)
                //    {
                //        if (httpstatusCode.IsNull())
                //        {
                //            result.Message = $"{url}: cannot get Status Code";
                //            return result;
                //        }

                //        if ((int) httpstatusCode.StatusCode >= 400)
                //        {
                //            result.Message = $"{url} return {httpstatusCode.StatusCode}";
                //            return result;
                //        }
                //    }
                //}
                //catch (Exception e)
                //{
                //    Console.WriteLine(e);
                //    result.Message = e.Message;
                //    return result;
                //}


                OpenUrl(url, setting);

                result.HttpStatusCode = HttpStatusCode;
                if (Error)
                {
                    Console.WriteLine($"{url} Load Error");
                    result.Message = ErrorMessage;
                    result.Success = false;
                    result.Url = url;
                    return result;
                }

                var ntaRawJs = @"
                    (function() {
                        return window.performance.timing;
                     })();
                    ";
                var response = Page.EvaluateScriptAsync(ntaRawJs).Result;

                if (response.Success)
                {
                    dynamic ntaTime = response.Result;
                    ntaTime.Url = url;

                    //ntaTime.Success = true;
                    //22Jan12
                    ntaTime.Message = $"{response.Message}\n {ErrorMessage}";
                    ntaTime.HttpStatusCode = HttpStatusCode;
                    ntaTime.Success = !Error;


                    return ntaTime;
                }

                Console.WriteLine(response.Message);
                result.Message = response.Message;
                result.Success = false;
                result.Url = url;
                return result;
            }
            catch (Exception e)
            {
                Console.WriteLine("GetNTARaw error");
                Console.WriteLine(e);
            }

            return null;
        }

        //https://developer.mozilla.org/en-US/docs/Web/API/Navigation_timing_API
        //https://w3c.github.io/navigation-timing/
        public object GetNTARaw(string url,
            string username = "",
            string password = "")
        {
            return GetNTARaw(url, new
            {
                username, password
            });
        }


        public NavigationTimeAnalysis GetNTA(string url,
            string username = "",
            string password = "")
        {
            return GetNTA(url, new { username, password });
        }

        public NavigationTimeAnalysis GetNTA(string url,
            object setting)
        {
            try
            {
                var thisSetting = setting.ToJObject();

                var ntaRaw = GetNTARaw(url, setting);

                if (ntaRaw.IsNull())
                {
                    Console.WriteLine($"GetNTA: {url} return null");
                    return new NavigationTimeAnalysis();
                }

                var result = new NavigationTimeAnalysis(new NavigationTiming(ntaRaw));
                //220803.16
                result.Url = url;
                result.DisplayName = thisSetting.GetJToken("displayname")?.ToString() ?? url;

                thisSetting.Remove("password");
                thisSetting.Remove("Password");
                result.Setting = thisSetting.ToObject<Dictionary<string, string>>();
                return result;
            }
            catch (Exception e)
            {
                Console.WriteLine($"GetNTA error: {url}");
                Console.WriteLine(e);
            }

            return null;
        }


        public OperationStatus SaveNTACache(string url
            , object setting = null)
        {
            var opStatus = new OperationStatus();

            try
            {
                var nta = GetNTA(url, setting);
                if (nta.IsNull())
                {
                    opStatus.Status = false;
                    opStatus.Message = $"{url} no data return";
                    return opStatus;
                }

                var thisSetting = setting.ToJObject();
                var rootFolder = thisSetting.GetJToken("rootFolder")?.ToString() ?? Path.GetTempPath();
                var cacheFolder = thisSetting.GetJToken("cacheFolder")?.ToString() ?? Path.Combine(rootFolder, "Cache");

                var addDatetime = thisSetting.GetJToken("addDatetime")?.ToObject<bool>() ?? true;
                if (!Directory.Exists(cacheFolder)) Directory.CreateDirectory(cacheFolder);
                var cacheFile = "FSWMC_";
                cacheFile += url.Split(Path.GetInvalidFileNameChars()).JoinFormat("_", "");

                //1027.21 15

                var lastFilename = cacheFile;
                var saveLastFile = false;

                if (addDatetime)
                {
                    lastFilename += "~~last.json";

                    saveLastFile = thisSetting.GetJToken("lastFile")?.ToObject<bool>() ?? true;
                    if (saveLastFile)
                    {
                    }

                    cacheFile += $"~~{DateTime.Now.ToString("yyyyMMddHHmmss")}";
                }
                else
                {
                    saveLastFile = thisSetting.GetJToken("lastFile")?.ToObject<bool>() ?? false;
                }

                cacheFile += ".json";

                var cachePath = Path.Combine(cacheFolder, cacheFile);

                opStatus.Trace.Add($"cachePath: {cacheFile}");

                //open file stream
                using (var file = File.CreateText(cachePath))
                {
                    var serializer = new JsonSerializer();
                    //serialize object directly into file stream
                    serializer.Serialize(file, nta);
                }

                //1027.21 15
                if (saveLastFile)
                {
                    var lastPath = Path.Combine(cacheFolder, lastFilename);
                    //open file stream
                    using (var file = File.CreateText(lastPath))
                    {
                        var serializer = new JsonSerializer();
                        //serialize object directly into file stream
                        serializer.Serialize(file, nta);
                    }
                }

                opStatus.Data = nta;
                opStatus.Message = $"Save to {cachePath}";
                var captureName = thisSetting.GetJToken("CaptureName")?.ToString() ?? string.Empty;
                if (nta.Success)
                    if (captureName.IsNotEmpty())
                        SaveScreenshot(captureName, setting);
            }
            catch (Exception e)
            {
                opStatus.Trace.Add($"SaveNTACache: error {e.Message}");
                Console.WriteLine(e);
                //throw;
            }


            return opStatus;
        }
    }
}