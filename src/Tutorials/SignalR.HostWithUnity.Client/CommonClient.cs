using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNet.SignalR.Client;

namespace SignalR.HostWithUnity.Client
{
    public class CommonClient
    {
        private TextWriter _traceWriter;

        public CommonClient(TextWriter writer)
        {
            _traceWriter = writer;
        }
        public async Task RunAsync(string url)
        {
            try
            {
                await RunDemo(url);
            }
            catch(HttpClientException httpClientException)
            {
                _traceWriter.WriteLine($"HttpClientException: {httpClientException.Response}");
                throw;
            }
            catch (Exception exp)
            {
                _traceWriter.WriteLine($"Exception: {exp}");
                throw;
            }
        }

        private async Task RunDemo(string url)
        {
            var hubConnection = new HubConnection(url);
            hubConnection.TraceWriter = _traceWriter;

            var hubProxy = hubConnection.CreateHubProxy("myhub");
            hubProxy.On<string>("displayMessage",
                (data) =>
            {
                hubConnection.TraceWriter.WriteLine(data);
            });
            await hubConnection.Start();
            hubConnection.TraceWriter.WriteLine($"transport.Name={hubConnection.Transport.Name}");

            
            await hubProxy.Invoke("AddMessage", "RunDemo", "Hello Caller!");
        }
    }
}