using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using Status.DataConnector.DataSources.SimulationDataProvider.DataItems;
using Status.DataConnector.DataSources.SimulationDataProvider.Common.Dialogs;

namespace Status.DataConnector.DataSources.SimulationDataProvider.Common.Commands
{
    class AddFolderCommand : SimulationProviderCommandBase
    {
        SimTreeItem _selectedItem = null;

        public AddFolderCommand(SimTreeItem selectedItem)
        {
            _selectedItem = selectedItem;
        }

        public override bool CanExecute(object parameter)
        {
            bool canExecute = false;

            if(_selectedItem != null)
            {
                canExecute = true;    
            }

            return canExecute;
        }

        public override void Execute(object parameter)
        {
            AddNewDialog dlg = new AddNewDialog();
            if(_selectedItem.ObjectBase is ConfiguredFolderDescription)
            {                
                if(dlg.ShowDialog() == true)
                {
                    ConfiguredFolderDescription folder = _selectedItem.ObjectBase as ConfiguredFolderDescription;
                    folder.Add(new ConfiguredFolderDescription(dlg.FolderName));
                    _selectedItem.ReloadChildren();
                }                
            }
            else
            {
                if(dlg.ShowDialog() == true)
                {
                    // Selected item is a data item, need to assign folder to it's parent folder
                    SimTreeItem parent = _selectedItem.Parent as SimTreeItem;
                    parent.Children.Add(new SimTreeItem(new ConfiguredFolderDescription(dlg.FolderName), parent));
                }
            }
        }
    }
}
