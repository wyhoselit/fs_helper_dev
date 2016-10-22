using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Reflection;
using FsHelper.Twm.Repository;
using log4net;
using Nancy.Bootstrapper;

namespace FsWeb.WebApp.Modules.Twm.Core
{
    public class TwmRepoRegistrations : IRegistrations
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        //private static readonly ICollection<TypeRegistration> _typeRegistrations;
        //private static readonly ITwmRepository twmRepo;

        //static TwmRepoRegistrations()
        //{
        //    twmRepo = new TwmRepository();
        //}


        public IEnumerable<TypeRegistration> TypeRegistrations
        {
            get
            {
                //Lifetime.Singleton // createone
                 //Lifetime.Transient // create on each request

                Logger.Debug("TwmRepoRegistrations: Wired ");
                return new Collection<TypeRegistration>
                {
                    new TypeRegistration(typeof (ITwmRepository), typeof (TwmRepository))
                };
            }
        }

        public IEnumerable<CollectionTypeRegistration> CollectionTypeRegistrations { get; }
        public IEnumerable<InstanceRegistration> InstanceRegistrations { get; }
    }
}