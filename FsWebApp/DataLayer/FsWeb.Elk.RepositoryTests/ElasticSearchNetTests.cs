using System;
using Elasticsearch.Net;
using Foreshow.Helper;
using FsWeb.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nest;

namespace FsWeb.Elk.RepositoryTests
{
    [TestClass]
    public class ElasticSearchNetTests
    {
        [TestMethod]
        public void GetSearchTest()
        {
            var response = GetSingleConnection().Search<ScomConnectorConfiguration>(
                    s => s.From(0)
                            .Size(10)
                            .Query(q => q.Match(mq =>mq.Field(f => f.Active).Query("true")))
                            .Index("scomconnectorsetting")
                            
                ); 
            Console.WriteLine("response: " + response.Documents.ToJson());
        }
        [TestMethod]
        public void GetDocumentTest()
        {
            var client = GetSingleConnection();
            var response = client.Get<ScomConnectorConfiguration>(1, idx => idx.Index("ScomConnectorSetting".ToLower()));
            var scomConfig = response.Source;

            Console.WriteLine($"scomConfig: {scomConfig.ToJson()}");
        }

        [TestMethod]
        public void IndexingTest()
        {
            var scomConnector = new ScomConnectorConfiguration
            {
                Id = 1,
                Active = true,
                ScomDbDataSource = "10.2.10.26",
                ScomDbDatabase = "OperationsManagerTp",
                ScomDbIntegratedSerurity = false,
                ScomDbUsername = "dashboard",
                ScomDbPassword = "dashboard".Encrypt(),
                CollectHealthState = true,
                CollectPerformance = true
            };
            var client = GetSingleConnection();
            var response = client.Index(scomConnector, idx => idx.Index("ScomConnectorSetting".ToLower())); //or specify index via settings.DefaultIndex("mytweetindex");

            Console.WriteLine("Response: "+ response.ToJson());

        }


        public ElasticClient GetSingleConnection()
        {
            var node = new Uri("http://rd-elastic:9200");
            var settings = new ConnectionSettings(node);
            return new ElasticClient(settings);
        }
        
        public ElasticClient GetPoolConnection()
        {
            var nodes = new Uri[]
            {
                new Uri("http://rd-elastic:9200"),
                new Uri("http://10.2.5.120:9200"),
            };
            var pool = new StaticConnectionPool(nodes);
            var settings = new ConnectionSettings(pool);
            return new ElasticClient(settings);
        }
    }
}
