using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Status.Common.Diagnostics;
using Status.DataConnector.Interfaces;
using Status.Resources.StatusResources;
using Status.DataConnector.DataSources.SimulationDataProvider.DataItems;
using Status.DataConnector.Interfaces.Structures;
using System.Collections.ObjectModel;
using Status.Controls.UIControls;
using Status.DataConnector.DataSources.SimulationDataProvider.Common;
using System.IO;
using System.Xaml;

using Status.DataConnector.DataSources.SimulationDataProvider.Common.Commands;

namespace Status.DataConnector.DataSources.SimulationDataProvider
{
    /// <summary>
    /// The Configuration GUI for the Simulation Data Provider
    /// </summary>
    public partial class ConfigurationControl : UserControl, INotifyPropertyChanged
    {
        public ConfigurationControl()
        {
            InitializeComponent();

            
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            _configurableDataItems = new List<ConfiguredPropertyDescription>();
            PopulateConfigurableItems();

            if (_dataProvider.ConfiguredDataItemFolders != null && _dataProvider.ConfiguredDataItemFolders.Folders.Length > 0)
            {
                // No data item is selected, if this is visible, collapse it until we have a data item selected.
                if(gbxConfigProperty.Visibility == System.Windows.Visibility.Visible)
                    gbxConfigProperty.Visibility = System.Windows.Visibility.Collapsed;

                ResetUI();

                // Populate our hierarchical list with the stored data items
                lstDataItems.Items.Clear();                
                PopulateHierarchicalList();
            }
        }

        SimulationProvider _dataProvider = null;
        public event EventHandler IsDirtyChanged;

        List<ConfiguredPropertyDescription> _configurableDataItems = null;
        public ObservableCollection<ConfiguredPropertyDescription> ConfigurableDataItems 
        {
            get
            {
                if (_configurableDataItems == null)
                    return new ObservableCollection<ConfiguredPropertyDescription>();

                return new ObservableCollection<ConfiguredPropertyDescription>(_configurableDataItems);
            }
        }



        /// <summary>
        /// The simulation data provider being configured
        /// </summary>
        public IDataProvider DataProvider 
        {
            get 
            {
                return _dataProvider;  
            }
            set 
            { 
                _dataProvider = value as SimulationProvider;
                this.DataContext = _dataProvider;
            } 
        }

        internal bool Save()
        {
            try
            {
                _dataProvider.DisplayName = txtDataProviderName.Text;
                _dataProvider.UpdateRate = Convert.ToUInt32(txtUpdateRate.Text);
                                
                SaveConfiguredItems();

                return true;
            }
            catch (Exception ex)
            {                
                SResult.Create(ex, StatusStrings.UNABLE_TO_SAVE_PROVIDER, "").ShowMessage();
                return false;
            }
        }

        #region User Configurable Data Items

        private void PopulateConfigurableItems()
        {
            lstDataItems.DataContext = _configurableDataItems;
            _configurableDataItems.Add(new ConfiguredPropertyDescription("Ramp", txbFolderName.Text + "/Ramp", AttributeDataType.Double, DataItemKinds.RampDataItem));
            _configurableDataItems.Add(new ConfiguredPropertyDescription("Random Double", txbFolderName.Text + "/Random Double", AttributeDataType.Double, DataItemKinds.RandomDoubleDataItem));
            _configurableDataItems.Add(new ConfiguredPropertyDescription("Random Int", txbFolderName.Text + "/Random Int (Ranged)", AttributeDataType.Int32, DataItemKinds.RandomIntRanged));
            _configurableDataItems.Add(new ConfiguredPropertyDescription("Random Int Array", txbFolderName.Text + "/Random Int Array (Ranged)", AttributeDataType.Array, DataItemKinds.RandomIntArrayDataItem));

            OnPropertyChanged("ConfigurableDataItems");
        }

        private void ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if(IsLoaded)
            {
                ConfiguredPropertyDescription desc = cboDataItems.SelectedItem as ConfiguredPropertyDescription;

                if(desc != null)
                    txbDisplayName.Text = desc.DisplayName;
            }
        }

        private void txbDisplayName_LostFocus(object sender, RoutedEventArgs e)
        {
            if(cboDataItems.SelectedItem != null)
            {
                ConfiguredPropertyDescription desc = cboDataItems.SelectedItem as ConfiguredPropertyDescription;
                desc.DisplayName = txbDisplayName.Text;
            }
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            if(txbFolderName.Text != null || txbFolderName.Text != string.Empty)
            {
                if(txbFolderName.Text != null)
                {
                    ConfiguredFolderDescription folder = new ConfiguredFolderDescription(txbFolderName.Text);

                    if (cboDataItems.SelectedItem != null && (txbDisplayName.Text != null || txbDisplayName.Text != string.Empty))
                    {
                        bool folderAlreadyExists = false;
                        foreach (SimTreeItem simItem in lstDataItems.Items)
	                    {
		                    folderAlreadyExists = AddToExistingItem(simItem, folder);

                            if (folderAlreadyExists)
                                break;
	                    }                        

                        if (!folderAlreadyExists)
                        {
                            AddFolder(folder);                                                     
                        }
                    }                          
                }
            }
        }

        private void AddFolder(ConfiguredFolderDescription folder)
        {
            folder.Add(new ConfiguredPropertyDescription(txbDisplayName.Text, folder.DisplayName + '/' + txbDisplayName.Text, GetAttributeDataType(), ((ConfiguredPropertyDescription)cboDataItems.SelectedItem).DataItemKind));
            lstDataItems.Items.Add(new SimTreeItem(folder, lstDataItems));
        }

        private void AddDataItem(SimTreeItem simItem)
        {
            if (simItem.ObjectBase is ConfiguredFolderDescription)
            {
                ConfiguredFolderDescription existingFolder = simItem.ObjectBase as ConfiguredFolderDescription;
                existingFolder.Add(new ConfiguredPropertyDescription(txbDisplayName.Text, existingFolder.DisplayName + "/" + txbDisplayName.Text, GetAttributeDataType(), ((ConfiguredPropertyDescription)cboDataItems.SelectedItem).DataItemKind));

                simItem.Children.Clear();
                simItem.ReloadChildren();
            }
        }

        private bool AddToExistingItem(SimTreeItem treeItem, ConfiguredFolderDescription compareFolder, bool success = false)
        {
            if (treeItem.DisplayName == compareFolder.DisplayName)
            {
                // Root folder is our comparefolder
                success = true;
                AddDataItem(treeItem);
            }
            else
            {
                foreach (SimTreeItem simItem in treeItem.Children)
                {
                    if (simItem.ObjectBase is ConfiguredFolderDescription)
                    {
                        if (compareFolder.DisplayName != treeItem.DisplayName)
                        {
                           if( AddToExistingItem(simItem, compareFolder, success))
                           {
                               success = true;
                           }
                        }
                    }
                }
            }

            return success;
        }

        private bool DetermineItemExists(SimTreeItem simItem)
        {
            bool alreadyExists = false;
            foreach (SimTreeItem child in simItem.Children)
            {
                if(txbDisplayName.Text == child.DisplayName)
                {
                    alreadyExists = true;
                }
            }

            return alreadyExists;
        }

        private uint GetAttributeDataType()
        {
            ConfiguredPropertyDescription propDesc = cboDataItems.SelectedItem as ConfiguredPropertyDescription;

            return propDesc.DataType;
        }

        string _currWorkingDir = string.Empty;
        private void lstDataItems_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            ClearStackPanels();
            
            SimTreeItem simItem = lstDataItems.SelectedItem as SimTreeItem;

            if (simItem != null)
            {
                _currWorkingDir = simItem.BrowsePath;

                if(simItem.ObjectBase is ConfiguredPropertyDescription)
                {
                    ConfiguredPropertyDescription propDesc = simItem.ObjectBase as ConfiguredPropertyDescription;
                    LoadDataItemConfiguration(propDesc.DataItem);
                    gbxConfigProperty.Visibility = System.Windows.Visibility.Visible;
                }
                else
                {
                    txbFolderName.Text = lstDataItems.SelectedItem.DisplayName;
                    gbxConfigProperty.Visibility = System.Windows.Visibility.Collapsed;
                }
            }
            else
            {
                _currWorkingDir = string.Empty;
            }


        }

        private void LoadDataItemConfiguration(IDataItem dataItem)
        {
            SimulatedItem simulatedItem = dataItem as SimulatedItem;
            foreach (string propName in simulatedItem.Properties)
            {
                stkLabels.Children.Add(CreateTextBlock(propName));               
                CreateTextBox(simulatedItem, propName);
            }
            
        }

        private TextBlock CreateTextBlock(string propName)
        {
            TextBlock txtBlock = new TextBlock();
            txtBlock.Text = propName;           
            
            return txtBlock;
        }

        private void CreateTextBox(SimulatedItem simItem, string propName)
        {
            TextBox txb = new TextBox();
            txb.Margin = new Thickness(5);

            // Bind the data items property value to the textbox
            Binding propertyValueBinding = new Binding();
            propertyValueBinding.Source = simItem;
            propertyValueBinding.Path = new PropertyPath(simItem.GetType().GetProperty(propName));
            propertyValueBinding.Mode = BindingMode.TwoWay;
            txb.SetBinding(TextBox.TextProperty, propertyValueBinding);

            stkTextBoxes.Children.Add(txb);
        }

        private void ClearStackPanels()
        {
            stkLabels.Children.Clear();
            stkTextBoxes.Children.Clear();
        }

        private void SaveConfiguredItems()
        {
            List<ConfiguredFolderDescription> folders = new List<ConfiguredFolderDescription>();
            foreach (SimTreeItem treeItem in lstDataItems.Items)
            {
                if (treeItem.ObjectBase is ConfiguredFolderDescription)
                {
                    ConfiguredFolderDescription folder = treeItem.ObjectBase as ConfiguredFolderDescription;
                    folders.Add(folder);                    
                }
            }

            _dataProvider.ConfiguredDataItemFolders = new ConfiguredDataItemDescriptions(folders);
        }

        private void btnSaveDataItems_Click(object sender, RoutedEventArgs e)
        {
            SaveConfiguredItems();
        }

        private void PopulateHierarchicalList()
        {
            for (int i = 0; i < _dataProvider.ConfiguredDataItemFolders.Folders.Length; ++i)
            {             
                lstDataItems.Items.Add(new SimTreeItem(new ConfiguredFolderDescription(_dataProvider.ConfiguredDataItemFolders.Folders[i].DisplayName, _dataProvider.ConfiguredDataItemFolders.Folders[i].Properties.ToArray(), _dataProvider.ConfiguredDataItemFolders.Folders[i].SubFolders.ToArray()), lstDataItems));
            }           
        }

        private void lstDataItems_MouseRightButtonUp(object sender, MouseButtonEventArgs e)
        {
            lstDataItems.ContextMenu = new ContextMenu();

            MenuItem mnuAddFolder = new MenuItem();
            MenuItem mnuDelete = new MenuItem();

            mnuAddFolder.Header = "Add Sub Folder";
            mnuDelete.Header = "Delete";

            // Add commands that perform the action of execution
            mnuAddFolder.Command = new AddFolderCommand(lstDataItems.SelectedItem as SimTreeItem);
            mnuDelete.Command = new DeleteCommand(lstDataItems);

            lstDataItems.ContextMenu.Items.Add(mnuAddFolder);
            lstDataItems.ContextMenu.Items.Add(mnuDelete);
        }

        private void ResetUI()
        {
            txbDisplayName.Text = string.Empty;
            txbFolderName.Text = string.Empty;
        }

        #endregion 

        #region INotifyPropertyChanged Members

        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged(string propertyName)
        {
            if(PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        #endregion 

    }
}
