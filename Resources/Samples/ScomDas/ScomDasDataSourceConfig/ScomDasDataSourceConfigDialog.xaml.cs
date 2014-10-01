
using System;


using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Shapes;
using System.Windows.Data;
using System.Windows.Media;
using Aurora.Interfaces;

using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Collections.ObjectModel;

using GenericBinding.Interfaces; 
using GenericBinding;

using Microsoft.EnterpriseManagement;
using System.Security;
using System.Reflection;
using System.Diagnostics;


namespace ScomDasDataSourceConfig
{

	/// <summary>
	/// User management
	/// </summary>
    enum Action
    {
        Adding,
        Deleteing,
        Editting,
        None
    }


    /// <summary>
    /// The configuration Window used to create a Process Monitor. Lauched by the menu item click in the 'Data Sources' menu
    /// </summary>
    public partial class ScomDasDataSourceConfigDialog : Window
    {
      
        public ScomDasDataSourceConfigDialog()
		{
			WindowStartupLocation = WindowStartupLocation.CenterOwner;
			InitializeComponent();
		}

        public override void EndInit()
        {
            base.EndInit();

            Init();
        }

		/// <summary>
		/// Initialization
		/// </summary>
        void Init()
        {
			// UI handlers
            _addButton.Click += new RoutedEventHandler(_addButton_Click);
            _deleteButton.Click += new RoutedEventHandler(_deleteButton_Click);
            _cancelButton.Click += new RoutedEventHandler(_cancelButton_Click);
            _applyButton.Click += new RoutedEventHandler(_applyButton_Click);
            _testButton.Click += new RoutedEventHandler(_testButton_Click);

            _txtboxDataSourceName.KeyUp += new KeyEventHandler(_txtbox_KeyUp);
			_txtboxComputer.KeyUp += new KeyEventHandler(_txtbox_KeyUp);
            _txtboxDataSourceUpdateRate.KeyUp += new KeyEventHandler(_txtbox_KeyUp);
            _txtboxUser.KeyUp += new KeyEventHandler(_txtbox_KeyUp);
            _txtboxPwd.KeyUp += new KeyEventHandler(_txtbox_KeyUp);
            _txtboxDomain.KeyUp += new KeyEventHandler(_txtbox_KeyUp); 

            _txtboxNAlerts.KeyUp += new KeyEventHandler(_txtbox_KeyUp);
            _txtboxNStates.KeyUp += new KeyEventHandler(_txtbox_KeyUp);
            _txtboxTopN.KeyUp += new KeyEventHandler(_txtbox_KeyUp);
            _txtboxKey.KeyUp += new KeyEventHandler(_txtbox_KeyUp); 
            _systemDataSourceListBox.SelectionChanged += new SelectionChangedEventHandler(_systemDataSourceListBox_SelectionChanged);

			// populate with previously configured servers
            PopulateDataSourceListBox();
            if (_systemDataSourceListBox.Items.Count > 0)
                _systemDataSourceListBox.SelectedIndex = 0;
            else
                Enable_Fields(false);

            GetTitle();
		}


		#region Properties

		/// <summary>
		/// The data source being editted
		/// </summary>
		ScomDasGenericClient.ScomDasGenericClient _dirtyDataSource = null;
			
	    const string DEFAULT_DATASOURCE_NAME = "SCOM_MS_Server";

		// manage our users
		Action _currentAction = Action.None;
        Action CurrentAction
        {
            get { return _currentAction; }
            set
            {
                _currentAction = value;
                UpdateButtonEnabledState();
            }
		}

		#endregion


		/// <summary>
		/// User clicked the delete data source button
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		void _deleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("You are about to remove a System Center data source configuration,\n please confirm.\n", "", MessageBoxButton.YesNo) == MessageBoxResult.No)
                return;

            ListBoxItem item = _systemDataSourceListBox.SelectedItem as ListBoxItem;
            if (item == null)
            {
                _deleteButton.IsEnabled = false;
                _testButton.IsEnabled = false;
                return;
            }

            ScomDasGenericClient.ScomDasGenericClient dataSource = item.Tag as ScomDasGenericClient.ScomDasGenericClient;

            if (GenericBindingManager.CurrentBindingManager.CanRemoveDataSource(dataSource) == false)
                return;

            GenericBindingManager.CurrentBindingManager.RemoveDataSource(dataSource);

            _deleteButton.IsEnabled = false;
            _testButton.IsEnabled = false;

            PopulateDataSourceListBox();

            _systemDataSourceListBox.SelectedIndex = _systemDataSourceListBox.Items.Count - 1;
            if (_systemDataSourceListBox.SelectedIndex == -1)
            {
                _txtboxDataSourceName.Text = "";
                _txtboxDataSourceUpdateRate.Text = "";
                _txtboxComputer.Text = "";
                _txtboxUser.Text = "";
                _txtboxPwd.Password = "";
                _txtboxDomain.Text = "";
                _txtboxNAlerts.Text = "";
                _txtboxNStates.Text = "";
                _txtboxTopN.Text = "";
                _txtboxNStates.Text = "";

                _txtboxKey.Text = "";

                Enable_Fields(false);
            }
        }

       
		/// <summary>
		/// User edit state transition hub
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
        void _txtbox_KeyUp(object sender, KeyEventArgs e)
        {
            switch (_currentAction)
            {
                case Action.Adding:
                    {
                        break;
                    }
                case Action.Deleteing:
                    break;
                case Action.Editting:
                    {
                        // if we're set as editting this is good, it is where we should be
                        break;
                    }
                case Action.None:
                    {
                        CurrentAction = Action.Editting;

                        ListBoxItem item = _systemDataSourceListBox.SelectedItem as ListBoxItem;
                        if (item != null)
                        {
                            _dirtyDataSource = item.Tag as ScomDasGenericClient.ScomDasGenericClient;
                        }
                        break;
                    }
                default:
                    break;
            }
        }


		/// <summary>
		/// User selected a different existing data source in the list
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
        void _systemDataSourceListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ListBoxItem item = _systemDataSourceListBox.SelectedItem as ListBoxItem;
            if (item == null)
            {
                _deleteButton.IsEnabled = false;
                _testButton.IsEnabled = false;
                return;
            }

            ScomDasGenericClient.ScomDasGenericClient dataSource = item.Tag as ScomDasGenericClient.ScomDasGenericClient;

            _txtboxDataSourceName.Text = dataSource.DisplayName;            
			_txtboxComputer.Text = dataSource.ComputerName;
            _txtboxUser.Text = dataSource.UserName;
            _txtboxDomain.Text = dataSource.Domain;
            _txtboxNAlerts.Text = dataSource.NAlerts;
            _txtboxNStates.Text = dataSource.NStates;
            _txtboxTopN.Text = dataSource.TopN;

            _txtboxKey.Text = dataSource.Key;
            _txtboxPwd.Password = dataSource.Decrypt(dataSource.Password, dataSource.ComputerName);
            _txtboxDataSourceUpdateRate.Text = dataSource.UpdateRate.ToString();
            _deleteButton.IsEnabled = true;
            _testButton.IsEnabled = true;

        }


		/// <summary>
		/// User clicked the apply button
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
        void _applyButton_Click(object sender, RoutedEventArgs e)
        {
            int updateRate = 30000;
            int nalerts = 0;
            int nstates = 0;
            int topn = 0;

            switch (_currentAction)
            {
                case Action.Adding:
                    {
                        if (String.IsNullOrEmpty(_txtboxDataSourceName.Text))
                        {
                            MessageBox.Show
                            (
                                Aurora.Resources.AuroraResourceStringManager.A_DATA_SOURCE_NAME_HAS_NOT_BEEN_SPECIFIED,
                                Aurora.Resources.AuroraResourceStringManager.ERROR_CAPTION_BAD_ROOT_OBJECT
                            );
                            Cursor = Cursors.Arrow;
                            return;
                        }
                        else if (String.IsNullOrEmpty(_txtboxComputer.Text) ||
                            String.IsNullOrEmpty(_txtboxUser.Text) ||
                            String.IsNullOrEmpty(_txtboxDomain.Text) ||
                            String.IsNullOrEmpty(_txtboxNAlerts.Text) ||
                             String.IsNullOrEmpty(_txtboxNStates.Text) ||
                            String.IsNullOrEmpty(_txtboxTopN.Text) ||
                            String.IsNullOrEmpty(_txtboxKey.Text))
                        {
                            MessageBox.Show
                            //Aurora.Tools.MessageBox.Show
                            (
                                "More information is needed for the configuration.",
                                Aurora.Resources.AuroraResourceStringManager.ERROR
                            );
                            Cursor = Cursors.Arrow;
                            return;
                        }

                        // check and see if the resource already exists
                        string name = _txtboxDataSourceName.Text;
                        name = name.Replace(" ", ""); // no spaces in names allowed
                        
                        
                        foreach (IGenericServer server in GenericBindingManager.CurrentBindingManager.DataSources)
                        {
                            if (name == server.DisplayName)
                            {
                                MessageBox.Show
                                (
                                    Aurora.Resources.AuroraResourceStringManager.A_DATA_SOURCE_WITH_THIS_NAME_ALREADY_EXISTS,
                                    Aurora.Resources.AuroraResourceStringManager.ERROR_CAPTION_BAD_ROOT_OBJECT
                                );
                                Cursor = Cursors.Arrow;
                                return;
                            }
                        }

                        try
                        {
                            updateRate = Convert.ToInt32(_txtboxDataSourceUpdateRate.Text);
                            nalerts = Convert.ToInt32(_txtboxNAlerts.Text);
                            nstates = Convert.ToInt32(_txtboxNStates.Text);
                            topn = Convert.ToInt32(_txtboxTopN.Text);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show
                               (
                                   ex.Message,
                                   Aurora.Resources.AuroraResourceStringManager.ERROR_CAPTION_BAD_ROOT_OBJECT
                               );
                            Cursor = Cursors.Arrow;
                            return;
                        }

                        // we're good to go! - Create our data source
                        ScomDasGenericClient.ScomDasGenericClient dataSource = new ScomDasGenericClient.ScomDasGenericClient(true);
						dataSource.BeginInit();
                        dataSource.DisplayName = name;
						dataSource.ComputerName = _txtboxComputer.Text;
                        dataSource.UpdateRate = updateRate;
                        dataSource.UserName = _txtboxUser.Text;
                        dataSource.Password = dataSource.Encrypt(_txtboxPwd.Password, dataSource.ComputerName);
                        dataSource.Domain = _txtboxDomain.Text;
                        dataSource.Key = _txtboxKey.Text;
                        dataSource.NAlerts = nalerts.ToString();
                        dataSource.NStates = nstates.ToString();
                        dataSource.TopN = topn.ToString();
						dataSource.EndInit(); //adds to bind manager


                        CurrentAction = Action.None;

                        PopulateDataSourceListBox();

                        foreach (ListBoxItem item in _systemDataSourceListBox.Items)
                        {
                            if (item.Content.ToString() == dataSource.DisplayName.ToString())
                                _systemDataSourceListBox.SelectedItem = item;
                        }

                        break;
                    }
                case Action.Deleteing:
                    break;
                case Action.Editting:
                    if (String.IsNullOrEmpty(_txtboxDataSourceName.Text))
                    {
                        MessageBox.Show
                        (
                            Aurora.Resources.AuroraResourceStringManager.A_DATA_SOURCE_NAME_HAS_NOT_BEEN_SPECIFIED,
                            Aurora.Resources.AuroraResourceStringManager.ERROR_CAPTION_BAD_ROOT_OBJECT
                        );
                        Cursor = Cursors.Arrow;
                        return;
                    }
                 
                    // get the update rate					
                    try
                    {
                        updateRate = Convert.ToInt32(_txtboxDataSourceUpdateRate.Text);
                        nalerts = Convert.ToInt32(_txtboxNAlerts.Text);
                        nstates = Convert.ToInt32(_txtboxNStates.Text);
                        topn = Convert.ToInt32(_txtboxTopN.Text);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show
                               (
                                   ex.Message,
                                   Aurora.Resources.AuroraResourceStringManager.ERROR_CAPTION_BAD_ROOT_OBJECT
                               );
                        Cursor = Cursors.Arrow;
                        return;
                    }
					
                    string newName = _txtboxDataSourceName.Text;                    
					_dirtyDataSource.ComputerName = _txtboxComputer.Text;
                    _dirtyDataSource.UserName = _txtboxUser.Text;
                    _dirtyDataSource.Password = _dirtyDataSource.Encrypt(_txtboxPwd.Password, _dirtyDataSource.ComputerName);
                    _dirtyDataSource.Domain = _txtboxDomain.Text;
                    _dirtyDataSource.Key = _txtboxKey.Text;
                    _dirtyDataSource.NAlerts = nalerts.ToString();
                    _dirtyDataSource.NStates = nstates.ToString();
                    _dirtyDataSource.TopN = topn.ToString();


                    // see if the name changed
                    if (_dirtyDataSource.DisplayName != newName)
                    {
                        if (GenericBinding.GenericBindingManager.CurrentBindingManager.ContainsName(newName))
                        {
                            MessageBox.Show
                               (
                                   Aurora.Resources.AuroraResourceStringManager.A_DATA_SOURCE_WITH_THIS_NAME_ALREADY_EXISTS,
                                   Aurora.Resources.AuroraResourceStringManager.ERROR_CAPTION_BAD_ROOT_OBJECT
                               );
                            Cursor = Cursors.Arrow;
                            return;
                        }

                        GenericBindingManager.CurrentBindingManager.RemoveDataSource(_dirtyDataSource);
                        _dirtyDataSource.DisplayName = newName;
                        GenericBindingManager.CurrentBindingManager.AddDataSource(_dirtyDataSource);

                    }

                    if (_dirtyDataSource.UpdateRate != updateRate)
                        _dirtyDataSource.UpdateRate = updateRate;

                    _dirtyDataSource = null;
                    GenericBinding.GenericBindingManager.CurrentBindingManager.Invalidate();

                    int selIndex = _systemDataSourceListBox.SelectedIndex;

                    CurrentAction = Action.None;

                    PopulateDataSourceListBox();

                    _systemDataSourceListBox.SelectedIndex = selIndex;

                    break;
                case Action.None:
                    break;
                default:
                    break;
            }
        }

		/// <summary>
		/// User clicked the Cancel Button
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
        void _cancelButton_Click(object sender, RoutedEventArgs e)
        {
            switch (_currentAction)
            {
                case Action.Adding:
                    {
                        _txtboxDataSourceName.Text = "";
                        _txtboxDataSourceUpdateRate.Text = "";
                        _txtboxComputer.Text = "";
                        _txtboxUser.Text = "";
                        _txtboxPwd.Password = "";
                        _txtboxDomain.Text = "";
                        _txtboxKey.Text = "";
                        _txtboxNAlerts.Text = "";
                        _txtboxNStates.Text = "";
                        _txtboxTopN.Text = "";



                        CurrentAction = Action.None;

                        // set UI back the way it was
                        int selIndex = _systemDataSourceListBox.SelectedIndex;
                        _systemDataSourceListBox.SelectedIndex = -1;
                        _systemDataSourceListBox.SelectedIndex = selIndex;

                        if (_systemDataSourceListBox.SelectedIndex == -1)
                            Enable_Fields(false);
                        
                        break;
                    }
                case Action.Editting:
                    {
                        _txtboxDataSourceName.Text = "";
                        _txtboxDataSourceUpdateRate.Text = "";
                        _txtboxComputer.Text = "";
                        _txtboxUser.Text = "";
                        _txtboxPwd.Password = "";
                        _txtboxDomain.Text = "";
                        _txtboxKey.Text = "";
                        _txtboxNAlerts.Text = "";
                        _txtboxNStates.Text = "";
                        _txtboxTopN.Text = "";

                        CurrentAction = Action.None;

                        // set UI back the way it was
                        int selIndex = _systemDataSourceListBox.SelectedIndex;
                        _systemDataSourceListBox.SelectedIndex = -1;
                        _systemDataSourceListBox.SelectedIndex = selIndex;

                        break;
                    }
                case Action.Deleteing:
                    break;
                case Action.None:
                    break;
                default:
                    break;
            }
        }

		/// <summary>
		/// Refereshes the UI
		/// </summary>
        void UpdateButtonEnabledState()
        {
            switch (_currentAction)
            {
                case Action.Adding:
                    {
                        _addButton.IsEnabled = false;
                        _applyButton.IsEnabled = true;
                        _cancelButton.IsEnabled = true;
                        _deleteButton.IsEnabled = false;
                        _testButton.IsEnabled = false;
                        btnClose.IsEnabled = false;
                        break;
                    }
                case Action.Deleteing:
                    {
                        break;
                    }
                case Action.Editting:
                    {
                        _addButton.IsEnabled = false;
                        _applyButton.IsEnabled = true;
                        _cancelButton.IsEnabled = true;
                        _deleteButton.IsEnabled = false;
                        _testButton.IsEnabled = false;
                        btnClose.IsEnabled = false;
                        break;
                    }
                case Action.None:
                    {
                        _addButton.IsEnabled = true;
                        _applyButton.IsEnabled = false;
                        _cancelButton.IsEnabled = false;
                        _deleteButton.IsEnabled = false;
                        _testButton.IsEnabled = false;
                        btnClose.IsEnabled = true;
                    }
                    break;
                default:
                    break;
            }
        }


		/// <summary>
		/// User cliecked add, want s a new data source
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
        void _addButton_Click(object sender, RoutedEventArgs e)
        {
            CurrentAction = Action.Adding;
            String strName = GetNewDatasourceName();

            _txtboxDataSourceName.Text = strName;
            _txtboxComputer.Text = "";
            _txtboxDataSourceUpdateRate.Text = "30000";
            _txtboxUser.Text = "";
            _txtboxPwd.Password = "";
            _txtboxDomain.Text = "";
            _txtboxKey.Text = "";
            _txtboxNAlerts.Text = "50";
            _txtboxNStates.Text = "50";
            _txtboxTopN.Text = "20";


            Enable_Fields(true);
        }

		/// <summary>
		/// Populates our editor with existing data soucres from the generic binding manager
		/// </summary>
        void PopulateDataSourceListBox()
        {
            _systemDataSourceListBox.Items.Clear();

            foreach (IGenericServer server in GenericBindingManager.CurrentBindingManager.DataSources)
            {
                if (server is ScomDasGenericClient.ScomDasGenericClient)
                {
                    CreateListBoxItemForDataSource(server as ScomDasGenericClient.ScomDasGenericClient, true);
                }
            }
        }

		/// <summary>
		/// Creates a list box item
		/// </summary>
		/// <param name="source"></param>
		/// <param name="add"></param>
		/// <returns></returns>
        ListBoxItem CreateListBoxItemForDataSource(ScomDasGenericClient.ScomDasGenericClient source, bool add)
        {
            ListBoxItem item = new ListBoxItem();
            item.Tag = source;
            item.Content = source.DisplayName;

            if (add)
                _systemDataSourceListBox.Items.Add(item);

            return item;
        }


        
		/// <summary>
		/// Gets a new data source name
		/// </summary>
		/// <returns></returns>
        internal string GetNewDatasourceName()
        {
            string key;
            for (int i = 1; i < int.MaxValue; ++i)
            {
                key = DEFAULT_DATASOURCE_NAME + i;

                if (GenericBinding.GenericBindingManager.CurrentBindingManager.ContainsName(key))
                    continue;

                return key;
            }

            return DEFAULT_DATASOURCE_NAME + 'e' + DateTime.Now.Ticks;
        }


		/// <summary>
		/// UI enable - disable
		/// </summary>
		/// <param name="_enable"></param>
        internal void Enable_Fields(bool _enable)
        {
            if (_enable == true)
            {
                _txtboxDataSourceName.IsEnabled = true;
                _txtboxDataSourceUpdateRate.IsEnabled = true;
                _txtboxComputer.IsEnabled = true;
                _txtboxUser.IsEnabled = true;
                _txtboxPwd.IsEnabled = true;
                _txtboxDomain.IsEnabled = true;
                _txtboxKey.IsEnabled = true;
                _txtboxNAlerts.IsEnabled = true;
                _txtboxNStates.IsEnabled = true;
                _txtboxTopN.IsEnabled = true;

            }
            else
            {
                _txtboxDataSourceName.IsEnabled = false;
                _txtboxDataSourceUpdateRate.IsEnabled = false;
                _txtboxComputer.IsEnabled = false;
                _txtboxUser.IsEnabled = false;
                _txtboxPwd.IsEnabled = false;
                _txtboxDomain.IsEnabled = false;
                _txtboxKey.IsEnabled = false;
                _txtboxNAlerts.IsEnabled = false;
                _txtboxNStates.IsEnabled = false;
                _txtboxTopN.IsEnabled = false;

            }
        }

        private void _testButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                ScomDasGenericClient.ScomDasGenericClient dataSource = new ScomDasGenericClient.ScomDasGenericClient();

                ManagementGroup mg;
                if (String.IsNullOrEmpty(_txtboxComputer.Text))
                {
                    mg = ManagementGroup.Connect("localhost");
                }
                else
                {
                    ManagementGroupConnectionSettings mgSettings =
                        new ManagementGroupConnectionSettings(_txtboxComputer.Text);
                    mgSettings.UserName = _txtboxUser.Text;
                    mgSettings.Domain = _txtboxDomain.Text;
                    string pwd = _txtboxPwd.Password;
                    char[] charArray = pwd.ToCharArray();
                    SecureString password = new SecureString();

                    for (int i = 0; i < charArray.Length; i++)
                        password.AppendChar(charArray[i]);

                    mgSettings.Password = password;
                    mg = ManagementGroup.Connect(mgSettings);

                    string msg = "";
                    if (mg.IsConnected)
                    {
                        object[] attributes = Assembly.GetExecutingAssembly().GetCustomAttributes(typeof(AssemblyCopyrightAttribute), false);
                        string entropy = null;
                        if (attributes.Length > 0)
                            entropy = ((AssemblyCopyrightAttribute)attributes[0]).Copyright;

                        string plainText = dataSource.Decrypt2(_txtboxKey.Text, entropy);
                        string[] txtSpliter = plainText.Split(@"|".ToCharArray());

                        DateTime dt = Convert.ToDateTime(txtSpliter[1]);

                        if ((txtSpliter[0] == mg.Name) && (dt > DateTime.UtcNow))
                            msg = "Successfully tried to";
                        else
                            msg = "A valid license key is required.\nFailed to";
                    }
                    else
                    {
                        msg = "Failed to";
                    }
                    MessageBox.Show(msg + " connect to the SCOM server.\n");
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Unsuccessfully connect to the SCOM server.\n" + "Please inform administrator of this situation.\n\nMsg:" +  ex.Message); }
        }

        private void GetTitle()
        {

            Version version = Assembly.GetEntryAssembly().GetName().Version;

            Assembly assembly = Assembly.GetExecutingAssembly();
            FileVersionInfo fvi = FileVersionInfo.GetVersionInfo(assembly.Location);
            string ver = fvi.FileVersion;

            //object[] attributes = Assembly.GetExecutingAssembly().GetCustomAttributes(typeof(AssemblyVersionAttribute), false);
            //if (attributes.Length > 0)
                //this.Title = "Foreshow Connector v" + ((AssemblyVersionAttribute)attributes[0]).Version +" for SCOM";
            //this.Title = "Foreshow Connector v" + version.ToString() + " for SCOM";
            this.Title = "Foreshow Connector v" + ver + " for SCOM";
        }



    }
}


