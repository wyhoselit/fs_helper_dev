using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Controls;

using Status.Controls.UIControls;
using Status.DataConnector.DataSources.SimulationDataProvider.DataItems;
using Status.Resources.StatusResources;
using Status.Common.Diagnostics;
using System.Collections.ObjectModel;
using Status.DataConnector.Interfaces;

namespace Status.DataConnector.DataSources.SimulationDataProvider.Common
{
    public class SimTreeItem : HierarchicalListItem
    {
        private string _displayName;
        private string _browsePath;

        public string BrowsePath { get { return _browsePath; } set { _browsePath = value; } }

        public SimTreeItem(object item, TreeView treeView)
            : base(treeView)
        {
            _objectBase = item;
            Init();
        }

        public SimTreeItem(object item, SimTreeItem parent)
            : base(parent)
        {
            _objectBase = item;            
           
            Init();
        }

        #region Private Methods

        private void Init()
        {
            if(_objectBase is ConfiguredFolderDescription)
            {
                ConfiguredFolderDescription folder = _objectBase as ConfiguredFolderDescription;
                DisplayName = folder.DisplayName;

                if (this.Parent != null)
                {                  
                    BrowsePath = ((SimTreeItem)this.Parent).BrowsePath + "/" + folder.DisplayName;
                }
                else
                    BrowsePath = folder.DisplayName;
                
                this.IconBrush = StatusIcons.GetBrush("View.png");
                ((ConfiguredFolderDescription)_objectBase).PropertyChanged += new System.ComponentModel.PropertyChangedEventHandler(SimTreeItem_PropertyChanged);
            }
            else if(_objectBase is ConfiguredPropertyDescription)
            {
                ConfiguredPropertyDescription propDesc = _objectBase as ConfiguredPropertyDescription;
                DisplayName = propDesc.DisplayName;

                if (this.Parent != null)
                {
                    //BrowsePath = propDesc.DisplayName + "/" + Parent.DisplayName;
                    BrowsePath = ((SimTreeItem)this.Parent).BrowsePath + "/" + propDesc.DisplayName;
                }

                this.IconBrush = StatusIcons.GetBrush("Asset.png");
                ((ConfiguredPropertyDescription)_objectBase).PropertyChanged += new System.ComponentModel.PropertyChangedEventHandler(SimTreeItem_PropertyChanged);
            }
        }

        private string GetItemDisplayName()
        {
            string unassignedString = "Unassigned";
            SResult sresult = SResult.Good;

            if(ObjectBase is ConfiguredFolderDescription)
            {
                ConfiguredFolderDescription folderDesc = ObjectBase as ConfiguredFolderDescription;

                if(folderDesc.DisplayName != null)
                {
                    return folderDesc.DisplayName;
                }
            }

            if(ObjectBase is ConfiguredPropertyDescription)
            {
                ConfiguredPropertyDescription propDesc = ObjectBase as ConfiguredPropertyDescription;

                if(propDesc.DisplayName != null)
                {
                    return propDesc.DisplayName;
                }
            }

            return unassignedString;
        }

        #endregion

        #region Overrides

        public override string ToString()
        {
            return DisplayName;
        }

        public override void LoadChildren()
        {
            if (_childrenLoaded && _children.Count > 0)
                return;

            // Get types
            if (_objectBase == null)
                return;

            _childrenLoaded = true;

            ObservableCollection<HierarchicalListItem> newChildren = new ObservableCollection<HierarchicalListItem>();
            
            if(_objectBase is ConfiguredFolderDescription)
            {
                ConfiguredFolderDescription folderDesc = _objectBase as ConfiguredFolderDescription;

                if (folderDesc.Properties.Length > 0)
                {
                    foreach (Object obj in folderDesc.Properties)
                    {
                        newChildren.Add(new SimTreeItem(obj, this));                        
                    }
                }

                if(folderDesc.SubFolders.Length > 0)
                {
                    foreach (Object obj in folderDesc.SubFolders)
                    {
                        newChildren.Add(new SimTreeItem(obj, this));
                    }
                }
            }

            ReOrderChildren(newChildren);            
        }

        #endregion

        #region Public Methods

        public void ReloadChildren()
        {
            _childrenLoaded = false;
            LoadChildren();
        }

        internal void ReOrderChildren()
        {
            if(this._children != null)
            {
                this._children = new ObservableCollection<HierarchicalListItem>(_children.OrderByAlphaNumeric(i => i.DisplayName));
            }

            OnPropertyChanged("Children");
        }

        internal void ReOrderChildren(ObservableCollection<HierarchicalListItem> newChildren)
        {
            try
            {
                if (this._children == null)
                {
                    this._children = new ObservableCollection<HierarchicalListItem>(newChildren.OrderByAlphaNumeric(i => i.DisplayName));
                }
                else
                {
                    this._children.Clear();

                    foreach (HierarchicalListItem newItem in newChildren.OrderByAlphaNumeric(i => i.DisplayName))
                    {
                        this._children.Add(newItem);
                    }
                }
            }
            catch(Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
            }
        }

        #endregion

        #region Property Changed Events

        private void SimTreeItem_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if(e.PropertyName == "DisplayName")
            {
                this.OnPropertyChanged("DisplayName");
                DisplayName = GetItemDisplayName();
            }
        }

        #endregion
    }
}
