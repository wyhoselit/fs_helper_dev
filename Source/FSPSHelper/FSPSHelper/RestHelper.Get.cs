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
                        opStatus.AddTrace($"Add Params {p.Key}: {p.Value}");
                        if (p.Value is Array || p.Value is IList)
                        {
                            if (p.Value is Array)
                            {
                                foreach (var v in (Array) p.Value)
                                {
                                    request.AddParameter(p.Key, v, ParameterType.GetOrPost);
                                }
                            }
                            else
                            {
                                foreach (var v in (IList) p.Value)
                                {
                                    request.AddParameter(p.Key, v, ParameterType.GetOrPost);
                                }
                            }
                        }
                        else
                        {
                            request.AddOrUpdateParameter(p.Key, p.Value);
                        }
                    }

                var response = restHelper.RestClient.Execute(request);
                opStatus.Status = response.IsSuccessful;

                if (response.IsSuccessful)
                {
                    var result = response.Content.ToObject();
                    result.AddTrace(opStatus.TraceLog);
                    return result;
                }

                opStatus.AddTrace($"Get {response.Server} not successful. return raw data");
                opStatus.AddTrace(response.Headers);
                opStatus.AddTrace(response.ErrorMessage);
                opStatus.Data = response.Content;

                return opStatus;
            }
            catch (Exception e)
            {
                opStatus.Exception(e);
                opStatus.Data = new
                {
                    header,
                    parameters,
                    requestUrl
                };
            }

            return opStatus;
        }
    }
}