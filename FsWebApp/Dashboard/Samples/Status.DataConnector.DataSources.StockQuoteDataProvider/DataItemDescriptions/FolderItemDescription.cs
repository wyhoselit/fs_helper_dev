using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using Status.Common.Diagnostics;
using Status.DataConnector.Interfaces;
using Status.Resources.CommonResources;
using Status.Resources.StatusResources;

namespace Status.DataConnector.DataSources.StockQuoteProvider.DataItems
{

    /// <summary>
    /// A data item description for a folder
    /// </summary>
    internal class FolderItemDescription : DataConnector.Common.DataItemDescription
    {
        internal FolderItemDescription(string displayName, bool hasChildren):
            base(displayName, hasChildren)
        {
          
        }


        // worker thread
        Thread m_WorkerThread;

        List<IDataItemDescription> _childrenToAdd = new List<IDataItemDescription>();

        internal void AddChild(IDataItemDescription child)
        {
            _childrenToAdd.Add(child);
        }



        /// <summary>
        /// Populate the available data items
        /// </summary>
        /// <returns></returns>
        public override SResult Browse()
        {
            // already done?
            if (_children.Count > 0)
            {
                return SResult.Good;
            }
            // the browse call is supposed to populate the children of this DataItemDescription async
            m_WorkerThread = new Thread(new ThreadStart(this.WorkerThreadFunction));

            m_WorkerThread.Name = StatusStrings.LOAD_DATA_DESCRIPTIONS;   // looks nice in Output window

            m_WorkerThread.Start();

            return SResult.Good;

        }

        
        /// <summary>
        /// Worker thread function adds our items async
        /// </summary>
        private void WorkerThreadFunction()
        {

            Application.Current.Dispatcher.Invoke(
            System.Windows.Threading.DispatcherPriority.Normal,
            new Action(
                delegate()
                {
                    lock (_children)
                    {
                        foreach (IDataItemDescription desc in _childrenToAdd)
                        {
                            _children.Add(desc);
                        }
                    }
                }));

        }
    }
}
