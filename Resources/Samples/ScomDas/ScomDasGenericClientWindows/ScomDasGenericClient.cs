
using System;
using System.Security.Cryptography;
using System.Text;
using System.Net;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;

using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using System.Security;

using System.Collections.Generic;
using System.Diagnostics;

using GenericBinding;
using GenericBinding.Interfaces;

using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using Microsoft.EnterpriseManagement;
using Microsoft.EnterpriseManagement.Common;
using Microsoft.EnterpriseManagement.Configuration;
using Microsoft.EnterpriseManagement.Monitoring;
using System.IO;
using System.Xml;
using System.Xml.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Threading;
using System.Reflection;


namespace ScomDasGenericClient
{
    /// <summary>
    /// A Generic DataSource that uses system processes on a computer as the source of data items available. 
    /// It provides and manages the root data item descriptions and the data items.
    /// </summary>
    public class ScomDasGenericClient : GenericBinding.BrowsableDataSourceBase
    {

        #region Constructor
        /// <summary>
        /// Constructor for design time
        /// </summary>
        public ScomDasGenericClient() : base(false) { }

        /// <summary>
        /// Constructor for runtime
        /// </summary>
        public ScomDasGenericClient(bool isDesignMode) : base(isDesignMode) { }

        #endregion


        /// <summary>
        /// Setup the class
        /// </summary>

        public override GenericResult BeginInit()
        {
            // we do support relative paths for this data source
            SupportsRelativePaths = true;

            //set time for polling           
            _timer.Elapsed += new System.Timers.ElapsedEventHandler(ServerTimer_Elapsed);

            Connect();

            return base.BeginInit();

        }

        #region Properties

        AnsycXml ansycxmlDelegate = null;
        IAsyncResult ar0 = null;

        internal static string ROOT = "Servers";     // do not translate



        /// <summary>
        /// Polled data 
        /// </summary>
        internal System.Timers.Timer _timer = new System.Timers.Timer();

        ManagementGroup mg;


        public string ComputerName { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string Domain { get; set; }
        public string NAlerts { get; set; }
        public string NStates { get; set; }
        public string TopN { get; set; }
        public string Key { get; set; }


        /// <summary>
        /// How fast the data items are updated in ms
        /// </summary>
        public int UpdateRate
        {
            get
            {
                return (Int32)_timer.Interval;

            }
            set
            {
                // out of range
                if (value <= 0)
                    value = 1000;

                _timer.Interval = value;

                FirePropertyChanged("UpdateRate");
            }
        }


        #endregion

        # region Connect to SDK
       
        /// <summary>
        /// Connect to an SDK Service by Using Specified User Credentials
        /// </summary>
        /// <param name="sdkServer">the server hosted the SDK Service</param>
        public bool GetConnection(string sdkServer)
        {
            if (String.IsNullOrEmpty(sdkServer))
            {
                mg = ManagementGroup.Connect("localhost");
            }
            else
            {
                ManagementGroupConnectionSettings mgSettings =
                    new ManagementGroupConnectionSettings(sdkServer);
                mgSettings.UserName = UserName;
                mgSettings.Domain = Domain;
                string pwd = this.Decrypt(Password,this.ComputerName);
                char[] charArray = pwd.ToCharArray();
                SecureString password = new SecureString();

                for (int i = 0; i < charArray.Length; i++)
                    password.AppendChar(charArray[i]);

                mgSettings.Password = password;
                mg = ManagementGroup.Connect(mgSettings);
            }
            return mg.IsConnected;
        }

        # endregion

        # region EncryptDecrypt

        public string Encrypt(string plainText, string entropy)
        {
            if (plainText == null) throw new ArgumentNullException("plainText");

            byte[] s_aditionalEntropy = Encoding.Unicode.GetBytes(entropy);

            var data = Encoding.Unicode.GetBytes(plainText);
            byte[] encrypted = ProtectedData.Protect(data, s_aditionalEntropy, DataProtectionScope.LocalMachine);
            return Convert.ToBase64String(encrypted);
        }
        public string Decrypt(string cipher, string entropy)
        {

            if (cipher == null) throw new ArgumentNullException("cipher");

            byte[] s_aditionalEntropy = Encoding.Unicode.GetBytes(entropy);
            byte[] data = Convert.FromBase64String(cipher);

            byte[] decrypted = ProtectedData.Unprotect(data, s_aditionalEntropy, DataProtectionScope.LocalMachine);
            return Encoding.Unicode.GetString(decrypted);
        }

        public string Encrypt2(string Message, string Passphrase)
        {
            byte[] Results;
            System.Text.UTF8Encoding UTF8 = new System.Text.UTF8Encoding();

            MD5CryptoServiceProvider HashProvider = new MD5CryptoServiceProvider();
            byte[] TDESKey = HashProvider.ComputeHash(UTF8.GetBytes(Passphrase));

            TripleDESCryptoServiceProvider TDESAlgorithm = new TripleDESCryptoServiceProvider();

            TDESAlgorithm.Key = TDESKey;
            TDESAlgorithm.Mode = CipherMode.ECB;
            TDESAlgorithm.Padding = PaddingMode.PKCS7;

            try
            {
                byte[] DataToEncrypt = UTF8.GetBytes(Message);
                ICryptoTransform Encryptor = TDESAlgorithm.CreateEncryptor();
                Results = Encryptor.TransformFinalBlock(DataToEncrypt, 0, DataToEncrypt.Length);
            }

            finally
            {
                TDESAlgorithm.Clear();
                HashProvider.Clear();
            }

            return Convert.ToBase64String(Results);
        }

        public string Decrypt2(string Message, string Passphrase)
        {
            byte[] Results;
            System.Text.UTF8Encoding UTF8 = new System.Text.UTF8Encoding();
            MD5CryptoServiceProvider HashProvider = new MD5CryptoServiceProvider();
            byte[] TDESKey = HashProvider.ComputeHash(UTF8.GetBytes(Passphrase));

            TripleDESCryptoServiceProvider TDESAlgorithm = new TripleDESCryptoServiceProvider();
            TDESAlgorithm.Key = TDESKey;
            TDESAlgorithm.Mode = CipherMode.ECB;
            TDESAlgorithm.Padding = PaddingMode.PKCS7;

            try
            {
                byte[] DataToDecrypt = Convert.FromBase64String(Message);
                ICryptoTransform Decryptor = TDESAlgorithm.CreateDecryptor();
                Results = Decryptor.TransformFinalBlock(DataToDecrypt, 0, DataToDecrypt.Length);

            }

            finally
            {
                TDESAlgorithm.Clear();
                HashProvider.Clear();
            }

            return UTF8.GetString(Results);
        }

        # endregion

        #region Connect - Disconnect




        /// <summary>
        /// Asks the datasource client to connect to the server  
        /// </summary>
        /// <returns></returns>
        protected override GenericResult OnConnect()
        {
            try
            {
                bool conn = GetConnection(ComputerName);
                if (!conn)
                {
                    return GenericResult.NO_COMMUNICATION;
                }
            }
            catch (Exception exception)
            {
                return new GenericResult(exception);
            }

            if (this.CreateAvailableItems2())
            {
                _timer.Start();
                return GenericResult.OK;
            }
            else
            {
                return GenericResult.ERROR;
            }
        }



        /// <summary>
        /// Asks the datasource client to disconnect from its server  
        /// </summary>
        /// <returns></returns>
        protected override GenericResult OnDisconnect()
        {
            _timer.Stop();
            return GenericResult.OK;
        }

        /// <summary>
        /// Clean Up
        /// </summary>
        new public void Dispose()
        {
            Disconnect();
        }

        #endregion

        #region Timer


        /// <summary>
        /// Update our values on a timer tick
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        void ServerTimer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {

            if (mg == null)
                GetConnection(this.ComputerName);
            else if (!mg.IsConnected)
                mg.Reconnect();

            if (_isSuspended == true)
                return;

            foreach (IGenericDataItem item in _genericDataItems)
            {
                ScomDasDataItem pdi = item as ScomDasDataItem;
                if (pdi != null)
                {
                    // update the data in our bound data item with the value of the specified process
                    updateDelegate delegateUpdate = new updateDelegate(goUpdateData);
                    delegateUpdate(pdi);
                    //pdi.UpdateData();
                    continue;
                }

            }

        }

        delegate void updateDelegate(ScomDasDataItem pdi);

        private void goUpdateData(ScomDasDataItem pdi)
        {
            pdi.UpdateData();
        }

        #endregion

        #region Subscribe - Unsubscribe


        protected override GenericResult OnSubscribe(string pathPart, string dataContextObject, ref IGenericDataItem item)
        {
            return base.OnSubscribe(pathPart, dataContextObject, ref item);
        }

        protected override GenericResult OnSubscribe(List<string> paths, ref List<IGenericDataItem> items)
        {
            //return null;
            foreach (string path in paths)
            {
                IGenericDataItem item = null;
                OnSubscribe(path, ref item);
                items.Add(item);
            }
            return GenericResult.OK;
        }

        /// <summary>
        /// Given a path from a generic data item description, provide a correcponding data item
        /// </summary>
        /// <param name="itemName"></param>
        /// <returns></returns>
        protected override GenericResult OnSubscribe(string path, ref IGenericDataItem item)
        {
             item = new ScomDasDataItem(path, mg ,this);
            ((ScomDasDataItem)item).UpdateData();
            base._genericDataItems.Add(item);
            return GenericResult.OK;
        }

        /// <summary>
        /// Takes a IGenericDataItems off scan
        /// </summary>
        /// <param name="itemName"></param>
        /// <returns></returns>
        protected override GenericResult OnUnSubscribe(IGenericDataItem item)
        {
            base._genericDataItems.Remove(item);
            return base.OnUnSubscribe(item);
        }

        #endregion

        #region AvailableItems

        void CreateAvailableItemsORG()
        {
            // reset
            _availableDataItems = new List<IGenericDataItemDescription>();
            _availableDataItems.Clear();
            ReadOnlyCollection<MonitoringFolder> parentFolders;
            parentFolders = mg.GetMonitoringFolders(
                new MonitoringFolderCriteria("Name='Microsoft.SystemCenter.Monitoring.ViewFolder.Root'"));
            if (parentFolders.Count != 1)
                throw new ApplicationException("Failed to retrieve the root folder on MS server");

            foreach (MonitoringFolder mf in parentFolders)
            {
                // add a MS root folder
                ScomDasDataItemDescription desc = new ScomDasDataItemDescription(null, this.mg, this);
                desc.DisplayName = mf.DisplayName;
                desc.HasChildren = true;
                desc.IsBindable = false;
                desc.PathPart = mf.Name;
                _availableDataItems.Add(desc);
            }
            SetXml();
        }

         /// <summary>
        /// Creates the list of the root Items or Folders that are available for binding
        /// </summary>
        void CreateAvailableItems()
        {
            try
            {
                // reset
                _availableDataItems = new List<IGenericDataItemDescription>();
                _availableDataItems.Clear();

                if ((ansycxmlDelegate == null) && (ar0==null))
                {
                    ansycxmlDelegate = new AnsycXml(SetXml);
                    ansycxmlDelegate.BeginInvoke(EndAnsycXmlCallBack, ansycxmlDelegate);
                }

                if (ansycxmlDelegate != null)
                {
                    if (!ar0.IsCompleted)
                        LogUtility.LogMessage("!ar0.IsCompleted");
                }

                //else if (!ar0.IsCompleted)
                //{
                //    ansycxmlDelegate.EndInvoke(ar0);
               //     ansycxmlDelegate = null;
               //     ar0 = null;
                //}

                string directoryString = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) 
                    + @"\Mobiform Software\StatusServerConfig";
                //string fileString = directoryString + @"\fsscomdas.xml";
                string fileString = directoryString + @"\" + this.DisplayName + @".xml";

                //if (!File.Exists(fileString))
                    //LogUtility.LogMessage("Can't find specific file: " + fileString);

                FileStream fs = new FileStream(fileString, FileMode.Open);
                XmlReader r = XmlReader.Create(fs);
                XElement root = XElement.Load(r);

                //XElement root = XElement.Load(fileString);

                // add a MS root folder
                ScomDasDataItemDescription desc = new ScomDasDataItemDescription(null, this.mg, this);
                desc.DisplayName = root.Attribute("DisplayName").Value;
                //desc.DisplayName = "Monitoring";
                desc.HasChildren = true;
                desc.IsBindable = false;
                desc.PathPart = "Microsoft.SystemCenter.Monitoring.ViewFolder.Root";
                //desc.PathPart = root.Attribute("Name").Value;
                _availableDataItems.Add(desc);
            }
            catch (Exception ex)
            {
                LogUtility.LogMessage("CreateAvailableItems Error: " + ex.Message);
            }

        }

        delegate void AnsycXml();

        void EndAnsycXmlCallBack(IAsyncResult ar)
        {
            LogUtility.LogMessage("EndAnsycXmlCallBack");
            AnsycXml asynDelegate = ar.AsyncState as AnsycXml;
            asynDelegate.EndInvoke(ar);
            asynDelegate = null;
            ar0 = null;
        }

        void Lhandler()
        {
            Exception ex = new Exception("A License Key is required to run this connector");
            FireLogEvent(ex);
            GenericResult gr = new GenericResult(ex);
            GenericBindingManager.CurrentBindingManager.CreateLogEntry(this, gr);
        }

        bool CreateAvailableItems2()
        {
            // reset
            _availableDataItems = new List<IGenericDataItemDescription>();
            _availableDataItems.Clear();

            try
            {
                if (mg == null)
                    GetConnection(this.ComputerName);
                else if (!mg.IsConnected)
                    mg.Reconnect();
            }
            catch (Exception ex)
            {
                LogUtility.LogMessage("CreateAvailableItems Error: 00" + ex.Message + Environment.NewLine+ "StackTrace: " + ex.StackTrace);
                Lhandler();
                return false;
            }

            if (string.IsNullOrEmpty(this.Key))
            {
                LogUtility.LogMessage("CreateAvailableItems Error 01: IsNullOrEmpty key");
                Lhandler();
                return false;
            }

            try
            {
                object[] attributes = Assembly.GetExecutingAssembly().GetCustomAttributes(typeof(AssemblyCopyrightAttribute), false);
                string entropy = null;
                if (attributes.Length > 0)
                    entropy = ((AssemblyCopyrightAttribute)attributes[0]).Copyright;

                string plainText = this.Decrypt2(this.Key, entropy);
                string[] txtSpliter = plainText.Split(@"|".ToCharArray());

                DateTime dt = Convert.ToDateTime(txtSpliter[1]);

                if ((txtSpliter[0] != mg.Name) || (dt < DateTime.UtcNow))
                {
                    Lhandler();
                    return false;
                }
            }
            catch (Exception ex)
            {
                LogUtility.LogMessage("CreateAvailableItems Error 02: " + ex.Message + Environment.NewLine + "StackTrace: " + ex.StackTrace);
                Lhandler();
                return false;
            }

            ReadOnlyCollection<MonitoringFolder> parentFolders = mg.GetMonitoringFolders(
                new MonitoringFolderCriteria("Name='Microsoft.SystemCenter.Monitoring.ViewFolder.Root'"));
            MonitoringHierarchyNode<MonitoringFolder> rootmhn = mg.GetMonitoringFolderHierarchy(parentFolders[0]);

            ScomDasDataItemDescription desc = new ScomDasDataItemDescription(null, this.mg, this);
            desc.DisplayName = parentFolders[0].DisplayName;
            desc.HasChildren = true;
            desc.IsBindable = false;
            desc.PathPart = parentFolders[0].Name;
            _availableDataItems.Add(desc);

            return true;
         
        }

        private bool setViews(MonitoringHierarchyNode<MonitoringFolder> mhn, ref ScomDasDataItemDescription desc, string pathPart)
        {
            MonitoringViewTypeCriteria viewCriteria = new MonitoringViewTypeCriteria("Name = 'Microsoft.SystemCenter.AlertViewType' or Name = 'Microsoft.SystemCenter.StateViewType' or Name='Microsoft.SystemCenter.PerformanceViewType'");
            ReadOnlyCollection<MonitoringViewType> viewTypes = this.mg.GetMonitoringViewTypes(viewCriteria);

            Guid AlertViewId = viewTypes[0].Id;
            Guid StateViewId = viewTypes[1].Id;
            Guid PerfViewId = viewTypes[2].Id;

            ManagementPackElementCollection<MonitoringView> folderViews = mhn.Item.GetItems<MonitoringView>();
            List<MonitoringView> folderViewsList = SortMV(folderViews);
            bool ret = false;
            foreach (MonitoringView v in folderViewsList)
            {
                if ((v.TypeID.Id == AlertViewId) || (v.TypeID.Id == StateViewId) || (v.TypeID.Id == PerfViewId))
                {
                    ret = true;
                    if (pathPart != null)
                    {
                        desc.DisplayName = v.DisplayName;

                        bool hasChildren = false;
                        bool isBindable = true;
                        if (v.TypeID.Id == PerfViewId)
                        {
                            hasChildren = true;
                            isBindable = false;
                        }
                        desc.HasChildren = hasChildren;
                        desc.IsBindable = isBindable;

                        desc.Description = v.Name;
                        desc.PathPart = pathPart + @"\" + v.Name;
                    }
                }
            }
            return ret;
        }
        private void setFolders(MonitoringHierarchyNode<MonitoringFolder> mhn, ref ScomDasDataItemDescription desc, string pathPart)
        {
            ReadOnlyCollection<MonitoringHierarchyNode<MonitoringFolder>> monitoringFolders = mhn.ChildNodes;
            List<MonitoringHierarchyNode<MonitoringFolder>> monitoringFoldersList = SortMHN(monitoringFolders);
            foreach (MonitoringHierarchyNode<MonitoringFolder> mf in monitoringFoldersList)
            {
                bool ChildNodes = false;
                if (mf.Item.DisplayName != "Global Views")
                {
                    desc.DisplayName = mf.Item.DisplayName;
                    
                    // To check if we have more views
                    if (setViews(mf, ref desc, null))
                    {
                        ChildNodes = true;
                    }
                    else if (mf.ChildNodes.Count > 0)
                        ChildNodes = true;

                    desc.HasChildren = ChildNodes;
                    desc.IsBindable = !ChildNodes;

                    desc.Description = mf.Item.DisplayName;
                    desc.PathPart = pathPart + @"\" + mf.Item.DisplayName;
                }
            } // end for
        }

        private void SetXml()
        {
            string directoryString = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData)
                + @"\Mobiform Software\StatusServerConfig";
            //string fileString = directoryString + @"\fsscomdas.xml";
            string fileString = directoryString + @"\" +  this.DisplayName  + @".xml";


            if (!mg.IsConnected)
                mg.Reconnect();

            ReadOnlyCollection<MonitoringFolder> parentFolders = mg.GetMonitoringFolders(
                new MonitoringFolderCriteria("Name='Microsoft.SystemCenter.Monitoring.ViewFolder.Root'"));
            MonitoringHierarchyNode<MonitoringFolder> rootmhn = mg.GetMonitoringFolderHierarchy(parentFolders[0]);

            //FileStream fs = new FileStream(fileString, FileMode.Create);
            FileStream fs = new FileStream(fileString, FileMode.Create, FileAccess.ReadWrite, FileShare.Read);

            XmlWriterSettings xsettings = new XmlWriterSettings();
            xsettings.Encoding = System.Text.Encoding.UTF8;
            XmlWriter xw = XmlWriter.Create(fs, xsettings);
            //XmlWriter xw = XmlWriter.Create(fileString, xsettings);
            xw.WriteStartDocument();

            // Root
            xw.WriteStartElement("RootFolder");
            xw.WriteAttributeString("DisplayName", parentFolders[0].DisplayName);

            xw.WriteStartElement("Id");
            xw.WriteString(parentFolders[0].Id.ToString());
            xw.WriteEndElement();

            xw.WriteStartElement("Name");
            xw.WriteString(parentFolders[0].Name);
            xw.WriteEndElement();

            // Get Root Views 1
            ReadOnlyCollection<MonitoringFolder> GVFolders = mg.GetMonitoringFolders(
                new MonitoringFolderCriteria("DisplayName='Global Views'"));
            MonitoringHierarchyNode<MonitoringFolder> gvmhn = mg.GetMonitoringFolderHierarchy(GVFolders[0]);
            setXmlViews(gvmhn, xw);

            // Get Root Views 2; Unix view is here...
            setXmlViews(rootmhn, xw);

            // Get Folders
            setXmlFolders(rootmhn, xw);

            xw.WriteEndElement(); //End of Root
            xw.WriteEndDocument();
           // xw.Close();
            xw.Flush();
            fs.Close();
        }
        private void setXmlFolders(MonitoringHierarchyNode<MonitoringFolder> mhn, XmlWriter xmlWriter)
        {
            ReadOnlyCollection<MonitoringHierarchyNode<MonitoringFolder>> monitoringFolders = mhn.ChildNodes;
            List<MonitoringHierarchyNode<MonitoringFolder>> monitoringFoldersList = SortMHN(monitoringFolders);
            foreach (MonitoringHierarchyNode<MonitoringFolder> mf in monitoringFoldersList)
            {
                bool moreViews = false;
                bool ChildNodes = false;
                if (mf.Item.DisplayName != "Global Views")
                {
                    xmlWriter.WriteStartElement("Folder");
                    xmlWriter.WriteAttributeString("DisplayName", mf.Item.DisplayName);

                    // To check if we have more views
                    if (setXmlViews(mf, null))
                    {
                        ChildNodes = true;
                        moreViews = true;
                    }
                    else if (mf.ChildNodes.Count > 0)
                        ChildNodes = true;

                    xmlWriter.WriteAttributeString("ChildNodes", ChildNodes.ToString());
                    xmlWriter.WriteStartElement("Id");
                    xmlWriter.WriteString(mf.Item.Id.ToString());
                    xmlWriter.WriteEndElement();
                    xmlWriter.WriteStartElement("Name");
                    xmlWriter.WriteString(mf.Item.Name);
                    xmlWriter.WriteEndElement();

                    // more views
                    if (moreViews)
                    setXmlViews(mf, xmlWriter);

                    // more folders
                    if (ChildNodes)
                        setXmlFolders(mf, xmlWriter);

                    // end of folder
                    xmlWriter.WriteEndElement();
                }

            } // end for
        }
        private bool setXmlViews(MonitoringHierarchyNode<MonitoringFolder> mhn, XmlWriter xmlWriter)
        {
            MonitoringViewTypeCriteria viewCriteria = new MonitoringViewTypeCriteria("Name = 'Microsoft.SystemCenter.AlertViewType' or Name = 'Microsoft.SystemCenter.StateViewType' or Name='Microsoft.SystemCenter.PerformanceViewType'");
            ReadOnlyCollection<MonitoringViewType> viewTypes = this.mg.GetMonitoringViewTypes(viewCriteria);

            Guid AlertViewId = viewTypes[0].Id;
            Guid StateViewId = viewTypes[1].Id;
            Guid PerfViewId = viewTypes[2].Id;

            ManagementPackElementCollection<MonitoringView> folderViews = mhn.Item.GetItems<MonitoringView>();
            List<MonitoringView> folderViewsList = SortMV(folderViews);
            bool ret = false;
            foreach (MonitoringView v in folderViewsList)
            {
                if ((v.TypeID.Id == AlertViewId) || (v.TypeID.Id == StateViewId) || (v.TypeID.Id == PerfViewId))
                {
                     ret = true;
                     if (xmlWriter != null)
                     {
                         xmlWriter.WriteStartElement("View");
                         xmlWriter.WriteAttributeString("DisplayName", v.DisplayName);

                         string typeID = "";
                         if (v.TypeID.Id == AlertViewId)
                             typeID = "Alert";
                         else if (v.TypeID.Id == StateViewId)
                             typeID = "State";
                         else if (v.TypeID.Id == PerfViewId)
                             typeID = "Perf";

                         xmlWriter.WriteAttributeString("TypeID", typeID);

                         xmlWriter.WriteStartElement("Id");
                         xmlWriter.WriteString(v.Id.ToString());
                         xmlWriter.WriteEndElement();

                         xmlWriter.WriteStartElement("Configuration");
                         xmlWriter.WriteString(v.Configuration);
                         xmlWriter.WriteEndElement();

                         xmlWriter.WriteStartElement("Name");
                         xmlWriter.WriteString(v.Name);
                         xmlWriter.WriteEndElement();

                         xmlWriter.WriteStartElement("Target");
                         xmlWriter.WriteString(ViewIdentifier(v.Target.ToString()));
                         xmlWriter.WriteEndElement();

                         xmlWriter.WriteEndElement();
                     }
                }
            }
            return ret;
        }
        private string ViewIdentifier(string str)
        {
            string[] Identifier = str.Split(@"=".ToCharArray());
            return Identifier[1];
        }


        private List<MonitoringView> SortMV(ManagementPackElementCollection<MonitoringView> mv)
        {
            return mv.OrderBy(x => x.DisplayName).ToList();
        }
        private List<MonitoringHierarchyNode<MonitoringFolder>> SortMHN(ReadOnlyCollection<MonitoringHierarchyNode<MonitoringFolder>> mf)
        {
            return mf.OrderBy(x => x.Item.DisplayName).ToList();
        }

        public override void RefreshAvailableDataItems()
        {
                this.CreateAvailableItems2();
        }



        /// <summary>
        /// Returns a list of properties that can be bound to for a specified item ID 
        /// </summary>
        /// <param name="item">The ItemID of the property</param>
        /// <returns>A list of property names</returns>
        protected override List<string> OnGetBindableProperties(IGenericDataItemDescription item)
        {
            // folders have no bindable props
            if (item.HasChildren)
                return new List<string>();
            else
            {
                List<string> bindableProperties = new List<string>();
                bindableProperties.Add("Value");
                return bindableProperties;
            }
        }


        #endregion

        
    }


}
