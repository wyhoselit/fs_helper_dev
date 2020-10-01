using System;
using System.Collections.Generic;
using FSPSHelper.Helper;
using FSPSHelper.Model;
using RestSharp;

namespace FSPSHelper
{
    public static partial class RestHelperExtensions
    {
        public static OperationStatus Post(
            this RestHelper restHelper,
            string requestUrl,
            Dictionary<string, object> header = null,
            Dictionary<string, object> parameters = null,
            object jsonBody = null
        )
        {
            var opStatus = new OperationStatus();
            opStatus.AddTrace($"Post: {restHelper.BaseUrl}{requestUrl}");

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

                if (jsonBody != null)
                {
                    opStatus.AddTrace("Add JsonBody");
                    opStatus.AddTrace(jsonBody);
                    if (jsonBody is string)
                    {
                        //request.AddJsonBody(jsonBody);
                        request.AddParameter("application/json", jsonBody, ParameterType.RequestBody);
                    }
                    else
                    {
                        //https://stackoverflow.com/questions/6312970/restsharp-json-parameter-posting/6313027
                        //request.AddJsonBody(jsonBody.ToJson());
                        request.AddParameter("application/json", jsonBody.ToJson(), ParameterType.RequestBody);
                    }

                    request.RequestFormat = DataFormat.Json;
                }

                var response = restHelper.RestClient.Execute(request, Method.POST);
                opStatus.Status = response.IsSuccessful;
                if (response.IsSuccessful)
                {
                    
                    var result =  response.Content.ToObject();
                    result.AddTrace(opStatus.TraceLog);
                    return result;
                }

                opStatus.AddTrace($"Post {response.Server} not successful. return raw data");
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
                    requestUrl,
                    jsonBody
                };
            }

            return opStatus;
        }
    }
}