using System.Collections.Generic;
using System.Reflection;
using log4net;

namespace FsWeb.Repository.Configuration
{
    public class WebAppContextHelper
    {
        private static readonly ILog Logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public WebAppContextHelper()
        {
            Migrations = new Dictionary<int, IList<string>>();

            MigrationVersionScom20160923();
        }
        public Dictionary<int, IList<string>> Migrations { get; set; }

        private void MigrationVersionScom20160923()
        {
            //http://hintdesk.com/sqlite-with-entity-framework-code-first-and-migration/
            
            IList<string> steps = new List<string>();
            steps.Add(@"ALTER TABLE ScomConnectorConfigurations ADD COLUMN 	ScomWebUrl nvarchar;");
            Migrations.Add(1, steps);
        }

        
    }
}
