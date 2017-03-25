using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Foreshow.Helper.Repository;

namespace FsHelper.Repository.Singleton
{
    public class RepositorySingleton : RepositoryBase<RepoDbContext>
    {
        //http://stackoverflow.com/questions/15222580/lazy-singleton-in-a-multithreaded-c-sharp-application
        //http://csharpindepth.com/Articles/General/Singleton.aspx
        private static readonly Lazy<RepositorySingleton> _instance
            = new Lazy<RepositorySingleton>(() => new RepositorySingleton());
        private static readonly object ThreadLock = new object();
        public static string abc;
        //I will use the service connection object in place of 'abc' in the application
        //assume that 'abc' is storing the connection object    

        private RepositorySingleton()
        { }

        public static RepositorySingleton Instance
        {
            get
            {
                if (_instance.IsValueCreated)
                {
                    return _instance.Value;
                }
                lock (ThreadLock)
                {
                    if (abc == null)
                    {
                        abc = "Connection stored in this variable";
                        Console.WriteLine("Connection Made successfully");
                    }
                }
                return _instance.Value;
            }
        }
    }
}
