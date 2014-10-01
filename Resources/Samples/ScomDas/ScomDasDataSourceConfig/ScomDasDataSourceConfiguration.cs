using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Media;

using GBMAN = GenericBinding.GenericBindingManager;
using GenericBinding.Interfaces;
using Aurora.Interfaces;

namespace ScomDasDataSourceConfig
{

    public abstract class ConfigurationBase : IGenericServerConfiguration
    {

        #region Private Members

        protected string _Description = "";
        protected string _DisplayName = "";
        protected Type _ServicedType = null;

        #endregion

        #region c'tor

        /// <summary>
        /// Initializes a new instance of the <see cref="ConfigurationBase"/> class.
        /// </summary>
        public ConfigurationBase() { }

        #endregion

        #region Virtual

        /// <summary>
        /// Called when [configure data sources].
        /// </summary>
        protected virtual void OnConfigureDataSources()
        {
            throw new NotImplementedException();
        }

        #endregion

        #region IGenericDataSourceConfiguration Members

        /// <summary>
        /// Configures the data sources.
        /// </summary>
        public void ConfigureDataSources()
        {
            OnConfigureDataSources();
        }

        /// <summary>
        /// Gets the description.
        /// </summary>
        /// <value>The description.</value>
        public string Description
        {
            get { return _Description; }
        }

        /// <summary>
        /// Gets the display name.
        /// </summary>
        /// <value>The display name.</value>
        public string DisplayName
        {
            get { return _DisplayName; }
        }

        /// <summary>
        /// Menu for Status Server Datasource 
        /// </summary>
        public string Category
        {
            get { return "System Center"; }
        }

        public Type ServicedType
        {
            get { return this._ServicedType; }
        }

        /// <summary>
        /// Gets the configured data sources.
        /// </summary>
        /// <returns></returns>
        public List<IGenericServer> GetConfiguredDataSources()
        {
            return GBMAN.CurrentBindingManager.DataSources.ToList();
        }

        #endregion

    }


    public class ScomDasDataSourceConfiguration : ConfigurationBase
    {

        #region c'tor

        /// <summary>
        /// Initializes a new instance of the <see cref="OPCDAConfiguration"/> class.
        /// </summary>
        public ScomDasDataSourceConfiguration()
        {
            _DisplayName = "SCOM Data Source"; // Menu for Status Server datasource
            //_Description = string.Empty;
            _Description = "Data sources that contain the information about performance, state & alert provided by an 'Microsoft System Center Operations Manager' system.";
            this._ServicedType = typeof(ScomDasGenericClient.ScomDasGenericClient);
        }

        #endregion

        #region Virtual

        /// <summary>
        /// Called when [configure data sources].
        /// </summary>
        protected override void OnConfigureDataSources()
        {

            ScomDasDataSourceConfigDialog dlg = new ScomDasDataSourceConfigDialog();

            if (Aurora.Interfaces.DesignerApplication.AuroraDesigner != null)
                Aurora.Interfaces.DesignerApplication.AuroraDesigner.SetWindowOwner(dlg);
            else
            {
                dlg.Resources = System.Windows.Application.Current.MainWindow.Resources;
                dlg.Owner = System.Windows.Application.Current.MainWindow;
            }

            if (dlg.ShowDialog() == true)
            {

            }
        }

        #endregion



    }
}
