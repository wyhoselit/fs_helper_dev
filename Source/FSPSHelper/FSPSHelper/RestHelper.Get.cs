using System;
using System.Collections;
using System.Collections.Generic;
using FSPSHelper.Helper;
using FSPSHelper.Model;
using RestSharp;

namespace FSPSHelper
{
    public static partial class RestHelperExtensions
    {
        public static OperationStatus Get(
            this RestHelper restHelper,
            string requestUrl,
            Dictionary<string, object> header = null,
            Dictionary<string, object> parameters = null
        )
        {
            var opStatus = new OperationStatus();
            opStatus.AddTrace($"get: {restHelper.BaseUrl}{requestUrl}");

            if (requestUrl.Length == 0) requestUrl = "/";
            try
            {
                var request = new RestRequest(requestUrl);

                if (header != null)
                    foreach (var h in header)
                    {
                        opStatus.AddTrace($"Add Header {h.Key}: {h.Value}");
                        request.AddOrUpdateParameter(h.Key, h.Value, ParameterType.HttpHeader);
                    }

                if (parameters != null)
                    foreach (var p in parameters)
                    {
                        if (p.Value is Array || p.Value is IList)
                        {
                            if (p.Value is Array)
                            {
                                foreach (var v in (Array) p.Value)
                                {
                                    //21'0104
                                    opStatus.AddTrace($"Add Params {p.Key}: {v}");
                                    request.AddParameter(p.Key, v, ParameterType.GetOrPost);
                                }
                            }
                            else
                            {
                                foreach (var v in (IList) p.Value)
                                {
                                    //21'0104
                                    opStatus.AddTrace($"Add Params {p.Key}: {v}");
                                    request.AddParameter(p.Key, v, ParameterType.GetOrPost);
                                }
                            }
                        }
                        else
                        {
                            //21'0104
                            opStatus.AddTrace($"Add Params {p.Key}: {p.Value}");
                            //22'0110 12H
                            request.AddOrUpdateParameter(p.Key, p.Value.ToString());
                        }
                    }
                //22'0110 12H
                var response = restHelper.RestClient.ExecuteAsync(request).Result; //.Execute(request);
                opStatus.Status = response.IsSuccessful;

                if (response.IsSuccessful)
                {
                    var result = response.Content.ToObject();
                    result.AddTrace(opStatus.TraceLog);
                    return result;
                }

                opStatus.AddTrace($"Get {response.Server} not successful. return raw data", true);
                Console.WriteLine(opStatus.TraceLog);
                opStatus.AddTrace(response.Headers);
                opStatus.AddTrace(response.ErrorMessage);
                opStatus.Data = response.Content;

                return opStatus;
            }
            catch (Exception e)
            {
                opStatus.AddTrace("RestHelperExtensions.Get exception: ", true);
                opStatus.AddTrace(e.Message);
                opStatus.Exception(e);
                opStatus.Data = new
                {
                    header,
                    parameters,
                    requestUrl
                };
            }

            //21'0116
            opStatus.Status = false;

            return opStatus;
        }
    }
}