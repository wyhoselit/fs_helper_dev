using System;
using System.Collections.Generic;
using System.Threading;
using System.Windows;
using System.Windows.Threading;
using Status.Common.Diagnostics;
using Status.DataConnector.Common;
using Status.DataConnector.Interfaces;
using Status.Resources.StatusResources;

namespace FsWeb.Status.Engine.DataItemDescriptions
{
    public class FolderItemDescription : DataItemDescription
    {
        private readonly List<IDataItemDescription> _childrenToAdd = new List<IDataItemDescription>();
        // worker thread
        private Thread m_WorkerThread;

        internal FolderItemDescription(string displayName, bool hasChildren) :
            base(displayName, hasChildren)
        {
        }

        internal void AddChild(IDataItemDescription child)
        {
            _childrenToAdd.Add(child);
        }

        public override SResult Browse()
        {
            // already done?
            if (_children.Count > 0)
            {
                return SResult.Good;
            }
            // the browse call is supposed to populate the children of this DataItemDescription async
            m_WorkerThread = new Thread(WorkerThreadFunction);

            m_WorkerThread.Name = StatusStrings.LOAD_DATA_DESCRIPTIONS; // looks nice in Output window

            m_WorkerThread.Start();

            return SResult.Good;
        }

        private void WorkerThreadFunction()
        {
            Application.Current.Dispatcher.Invoke(
                DispatcherPriority.Normal,
                new Action(
                    delegate
                    {
                        lock (_children)
                        {
                            foreach (var desc in _childrenToAdd)
                            {
                                _children.Add(desc);
                            }
                        }
                    }));
        }
    }
}