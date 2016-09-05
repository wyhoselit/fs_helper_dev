using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Controls;

using Status.DataConnector.DataSources.SimulationDataProvider.DataItems;

namespace Status.DataConnector.DataSources.SimulationDataProvider.Common.Commands
{
    class DeleteCommand : SimulationProviderCommandBase
    {
        TreeView _tree = null;
        public DeleteCommand(TreeView tree)
        {
            _tree = tree;
        }

        public override bool CanExecute(object parameter)
        {
            bool canExecute = false;
            if(_tree != null)
            {
                canExecute = true;
            }

            return canExecute;
        }

        public override void Execute(object parameter)
        {
            if (((SimTreeItem)_tree.SelectedItem).Parent is SimTreeItem)
            {
                SimTreeItem item = _tree.SelectedItem as SimTreeItem;

                item.Parent.Children.Remove(item);

                // Removing visibly from the tree isn't enough, need to remove it logically as well or it will be re-created on load
                if (item.Parent.ObjectBase is ConfiguredFolderDescription)
                {
                    ConfiguredFolderDescription folder = item.Parent.ObjectBase as ConfiguredFolderDescription;
                    List<ConfiguredPropertyDescription> tempList = folder.Properties.ToList();

                    for (int i = 0; i < tempList.Count; ++i)
                    {
                        if (item.DisplayName == tempList[i].DisplayName)
                            tempList.RemoveAt(i);
                    }
                        
                    folder.Properties = tempList.ToArray();

                }
               
            }
            else
            {
                _tree.Items.Remove(_tree.SelectedItem);
            }
        }
    }
}
