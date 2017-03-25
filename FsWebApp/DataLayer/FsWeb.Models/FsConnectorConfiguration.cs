using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace FsWeb.Models
{
    public class FsConnectorConfiguration
    {
        public int Id { get; set; }
        public string ConnectorType { get; set; }
        public string Server { get; set; }
        public string Database { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public int CacheDbSec { get; set; }
        public bool Active { get; set; }
        public DateTime LastUpdateTime { get; set; }
        public double NumberOfData { get; set; }

    }
}