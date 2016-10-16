using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FsDashboard.Model.ViewModel;

namespace FsWeb.WebApp.Modules.TwmTests.Helper
{
    public static class FsHealthStateSamples
    {

        public static List<FsHealthStateView> FsHealthStateViews
        {
            get
            {
                var healthStateViews = new List<FsHealthStateView>();

                healthStateViews.AddRange(
                    new []
                    {

                        //Process
                        new FsHealthStateView
                        {
                            HostAlias = "VML009",
                            DisplayName = "DAT_EPH_EPHProcess"
                        },
                        new FsHealthStateView
                        {
                            HostAlias = "RV2VM018",
                            DisplayName = "RV2VM018;Process: IRP02"
                        },
                        new FsHealthStateView
                        {
                            HostAlias = "X6250D6",
                            DisplayName = "X6250D6;Process: /usr/sbin/httpd"
                        },
                        //Service
                        new FsHealthStateView
                        {
                            HostAlias = "APSVM116",
                            DisplayName = "DAT_Service_INFA"
                        }, 
                        //URL
                        
                        new FsHealthStateView
                        {
                            HostAlias = "http://rv1vm008:8180/cim-Notification/index.jsp",
                            MonitorName = "GPU_URLcheck_cimap1 <urlcheck: http://rv1vm008:8180/cim-Notification/index.jsp>"
                        },

                        new FsHealthStateView
                        {
                            HostAlias = "http://rv1vm008:8180/cim-Notification/index.jsp",
                            MonitorName = "GP_URLcheck_S_CIM_rv1vm008 <urlcheck: http://rv1vm008:8180/cim-Notification/index.jsp>"
                        }, 
                        //Port
                        new FsHealthStateView
                        {
                            HostAlias = "VMD019",
                            DisplayName = "Port_VMD025_CCCEC"
                        },
                        //Database
                        new FsHealthStateView
                        {
                            HostAlias = "VME045",
                            FullName = "Microsoft.SQLServer.2014.Database:VME045.pcsdc.com.tw;MSSQLSERVER;dbOSC",
                            DisplayName = "dbOSC"
                        },

                        new FsHealthStateView
                        {
                            HostAlias = "VMD018",
                            FullName = "Microsoft.SQLServer.Database:VMD018.pcsdc.com.tw;MSSQLSERVER;distribution",
                            DisplayName = "distribution"
                        },

                    }
                    
                    
                    );

                return healthStateViews;
            }
            
        } 
    }
}
