using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Controls;
using Aurora.Interfaces;
using System.Windows;

namespace ScomDasDataSourceConfig
{
    public class ScomDasDataSourceConfig : StackPanel, IAuroraPlugin
    {
        public ScomDasDataSourceConfig() { }
        MenuItem mnuSystemDataSource = new MenuItem();
        MenuItem mnuSystemainMenu = new MenuItem();

        		/// <summary>
		/// When a project is opened, this plugin is loaded and passes us the root of the Object Model "IAuroraDesigner"
		/// </summary>
		/// <param name="designer"></param>
        public void Initialize(IAuroraDesigner designer)
        {
            MenuItem mnuDataSources = designer.AuroraMenu.FindName("mnuDataSources") as MenuItem;
            mnuSystemainMenu.Header = "System Center"; // Menu for Status Vision Designer
            mnuDataSources.Items.Add(mnuSystemainMenu);
            mnuSystemDataSource.Header = "SCOM Data Source"; // Menu for Status Vision Designer
            mnuSystemDataSource.Click += new RoutedEventHandler(mnuSystemDataSource_Click);
            mnuSystemainMenu.Items.Add(mnuSystemDataSource);


            // handle project manager close
            Aurora.Interfaces.IAuroraProjectManager _projectManager = designer.QueryInterface(typeof(Aurora.Interfaces.IAuroraProjectManager)) as Aurora.Interfaces.IAuroraProjectManager;
            if (_projectManager != null)
            {
                _projectManager.ProjectClosed += new ProjectEventHandler(_projectManager_ProjectClosed);
            }
        }

        /// <summary>
        /// Show our Scom Das Connector Config Dialog
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        void mnuSystemDataSource_Click(object sender, RoutedEventArgs e)
        {
            ScomDasDataSourceConfigDialog dlg = new ScomDasDataSourceConfigDialog();
            Aurora.Interfaces.DesignerApplication.AuroraDesigner.SetWindowOwner(dlg);
            dlg.ShowDialog();
        }

        /// <summary>
        /// Remove our menu entry when a project closes
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="project"></param>
        void _projectManager_ProjectClosed(object sender, object project)
        {
            Aurora.Interfaces.IAuroraDesigner designer = Aurora.Interfaces.DesignerApplication.AuroraDesigner;
            MenuItem mnuDataSources = designer.AuroraMenu.FindName("mnuDataSources") as MenuItem;
            mnuDataSources.Items.Remove(mnuSystemDataSource);
            mnuSystemDataSource.Click -= mnuSystemDataSource_Click;
        }

    }
}
