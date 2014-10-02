using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Foreshow.Helper;

namespace AppSampleTest
{
    public partial class FormSample : Form
    {
        private static readonly List<string> MpClassList = new List<string>
        {
            "Item1",
            "Item 2",
            "Item 3",
            "Item 4"

        };


        public FormSample()
        {
            InitializeComponent();

        }

        private void FormSample_Load(object sender, EventArgs e)
        {
            // Set the view to show details.
            listView_select.View = View.Details;
            // Allow the user to edit item text.
            listView_select.LabelEdit = true;
            // Allow the user to rearrange columns.
            listView_select.AllowColumnReorder = true;
            // Display check boxes.
            listView_select.CheckBoxes = true;
            // Select the item and subitems when selection is made.
            listView_select.FullRowSelect = true;
            // Display grid lines.
            listView_select.GridLines = true;
            // Sort the items in the list in ascending order.
            listView_select.Sorting = SortOrder.Ascending;

            var listViewItems = listView_select.Items;
            //http://stackoverflow.com/questions/3833482/how-do-i-allow-the-user-to-multi-check-with-the-checkedlistbox-through-the-shif

            // Create three items and three sets of subitems for each item.
            ListViewItem item1 = new ListViewItem("item1", 0);
            // Place a check mark next to the item.
            item1.Checked = true;
            item1.SubItems.Add("1");
            item1.SubItems.Add("2");
            item1.SubItems.Add("3");
            ListViewItem item2 = new ListViewItem("item2", 1);
            item2.SubItems.Add("4");
            item2.SubItems.Add("5");
            item2.SubItems.Add("6");
            ListViewItem item3 = new ListViewItem("item3", 0);
            // Place a check mark next to the item.
            item3.Checked = true;
            item3.SubItems.Add("7");
            item3.SubItems.Add("8");
            item3.SubItems.Add("9");

            listView_select.Columns.Add("Item Column", -2, HorizontalAlignment.Left);
            listView_select.Columns.Add("Column 2", -2, HorizontalAlignment.Left);
            listView_select.Columns.Add("Column 3", -2, HorizontalAlignment.Left);
            listView_select.Columns.Add("Column 4", -2, HorizontalAlignment.Center);
            //Add the items to the ListView.
            listView_select.Items.AddRange(new ListViewItem[] { item1, item2, item3 });
        //http://www.c-sharpcorner.com/UploadFile/mgold/ListViewInCSharp11172005021741AM/ListViewInCSharp.aspx


            //http://www.dotnetperls.com/checkedlistbox
            var checkedListCheckedItems = checkedListBox_Sample.Items;
            var mpClassList = new List<string>()
            {
            "Item1",
            "Item 3",
            };


            foreach (var mpClass in MpClassList)
            {
                var isChecked = true;

                if (mpClassList.Count > 0)
                {
                    isChecked = mpClassList.Any(f => f.Contains(mpClass)) ? true : false;
                }

       //         listViewItems.Add(mpClass);
                checkedListCheckedItems.Add(mpClass,isChecked);
            }

        }
    }
}
