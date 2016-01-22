using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FsWeb.RepositoryTests
{
    using System.IO;
    using System.Reflection;

    using Foreshow.Helper;

    using FsWeb.Models;
    using FsWeb.Repository;

    [TestClass]
    public class WebAppLogRepositoryTests
    {
        [TestMethod]
        public void CreateLogsSQLiteFileTest()
        {
        //http://www.codeproject.com/Articles/403936/log-Net-and-SQLite
        //https://dillieodigital.wordpress.com/2012/11/29/log4net-a-quick-start-tutorial-and-guide-with-mvc-and-sqlite/
        //http://logging.apache.org/log4net/release/faq.html
        //https://gist.github.com/Dillie-O/4170626
            var logDbPath = Path.Combine(Assembly.GetExecutingAssembly().GetFolder(), "Logs", "webappLogs.db");
            Console.WriteLine("LogPath: ". Add(logDbPath));
            //create log4net sqlite db.
            var logsqliteDb = new WebAppLogRepository(
                logDbPath
                );
            var debug =  logsqliteDb.GetList<Log4netDebug>();
            Console.WriteLine(debug.ToJson());
            Assert.AreEqual(true , File.Exists(logDbPath));

        }
    }
}
