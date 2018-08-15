using System;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;
using Foreshow.Helper.Model;

namespace Foreshow.Helper
{
    public static class NetworkExtensions
    {
        public static bool CheckHostName(this string hostname)
        {
            try
            {
                var dns = Uri.CheckHostName(hostname);
                return dns != UriHostNameType.Unknown;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public static OperationStatus CheckPort(this string ip, int port)
        {
            //https://stackoverflow.com/questions/30675646/check-whether-a-server-is-online-using-an-ip-and-port/30675721
            var opStatus = new OperationStatus {Status = true, Message = $"Check port: {ip}:{port}"};
            var tcpClient = new TcpClient();
            try
            {
                tcpClient.Connect(ip, port);
            }
            catch (Exception exp)
            {
                return OperationStatus.CreateFromException($"Check port Error: {ip}:{port}", exp);
            }

            return opStatus;
        }

        public static OperationStatus PingReply(this string ipaddress)
        {
            var opStatus = new OperationStatus {Status = true};
            try
            {
                //https://msdn.microsoft.com/en-us/library/system.net.networkinformation.pingreply%28v=vs.110%29.aspx?f=255&MSPPError=-2147217396
                var pingSender = new Ping();
                var options = new PingOptions();

                options.DontFragment = true;
                // Create a buffer of 32 bytes of data to be transmitted.
                var data = "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa";
                var buffer = Encoding.ASCII.GetBytes(data);
                var timeout = 120;
                var reply = pingSender.Send(ipaddress, timeout, buffer, options);
                opStatus.Status = (reply.Status == IPStatus.Success);
                opStatus.Message = $"Address: {reply.Address}\n" +
                                   $"RoundTrip time: {reply.RoundtripTime}\n" +
                                   $"Time to live: {reply.Options.Ttl}\n" +
                                   $"Buffer size: {reply.Buffer.Length}";
            }
            catch (Exception exp)
            {
                return OperationStatus.CreateFromException($"Ping Error to {ipaddress}", exp);
            }
            return opStatus;
        }
    }
}