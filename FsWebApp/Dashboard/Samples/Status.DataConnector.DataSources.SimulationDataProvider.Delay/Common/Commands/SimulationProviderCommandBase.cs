using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Input;

namespace Status.DataConnector.DataSources.SimulationDataProvider.Common.Commands
{
    class SimulationProviderCommandBase : ICommand
    {
        public SimulationProviderCommandBase()
        {

        }


        #region ICommand Members

        public event EventHandler CanExecuteChanged;

        public virtual void OnCanExecuteChanged()
        {
            if(CanExecuteChanged != null)
            {
                CanExecuteChanged(this, null);
            }
        }

        public virtual bool CanExecute(object parameter)
        {
            return true;
        }

        public virtual void Execute(object parameter)
        {
            // Execution logic
        }


        #endregion


    }
}
