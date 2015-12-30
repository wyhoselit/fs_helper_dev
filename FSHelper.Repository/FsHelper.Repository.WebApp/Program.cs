namespace FsHelper.Repository.WebApp
{
    #region

    using System.Reflection;

    using log4net;

    using Topshelf;

    #endregion

    internal class Program
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private static void Main(string[] args)
        {
            HostFactory.Run(
                x =>
                    {
                        x.Service<NancySelfHostService>(
                            s =>
                                {
                                    var hostUrl = "http://localhost:5555";
                                    s.ConstructUsing(name => new NancySelfHostService(hostUrl));
                                    s.WhenStarted(tc => tc.Start());
                                    s.WhenStopped(tc => tc.Stop());
                                });

                        x.RunAsLocalSystem();
                        x.UseLog4Net();
                        x.SetDescription("Fs Repository Host");
                        x.SetDisplayName("Foreshow Repository Host");
                        x.SetServiceName("FSHelperRepositoryHost");
                    });
        }
    }
}