using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Status.DataConnector.DataSources.SimulationDataProvider.Common.Dialogs
{
    /// <summary>
    /// Interaction logic for AddNewDialog.xaml
    /// </summary>
    public partial class AddNewDialog : Window
    {
        public AddNewDialog()
        {
            InitializeComponent();
        }

        public string FolderName { get; set; }
        private void OKButton_Click(object sender, RoutedEventArgs e)
        {
            if(FolderName != null)
            {
                DialogResult = true;
                this.Close();
            }
        }

        private void _txtBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (IsLoaded)
            {
                FolderName = _txtBox.Text;
                if (FolderName != null && FolderName != String.Empty && !FolderName.Equals("New Folder"))
                {
                    OKButton.IsEnabled = true;
                }
                else
                {
                    OKButton.IsEnabled = false;
                }
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            this.Close();
        }
    }
}
