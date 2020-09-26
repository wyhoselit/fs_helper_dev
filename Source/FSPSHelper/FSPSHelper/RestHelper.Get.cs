using System;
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
            opStatus.AddTrace($"get: {restHelper.RestClient.BaseHost} / {requestUrl}");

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
                        request.AddOrUpdateParameter(p.Key, p.Value);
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