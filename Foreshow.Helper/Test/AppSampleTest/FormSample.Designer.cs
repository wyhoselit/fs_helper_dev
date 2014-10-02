namespace AppSampleTest
{
    partial class FormSample
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.ListViewItem listViewItem1 = new System.Windows.Forms.ListViewItem(new string[] {
            "Test1",
            "Test stb"}, -1);
            this.tableLayoutPanel_Main = new System.Windows.Forms.TableLayoutPanel();
            this.groupBox_ListView = new System.Windows.Forms.GroupBox();
            this.listView_select = new System.Windows.Forms.ListView();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.checkedListBox_Sample = new System.Windows.Forms.CheckedListBox();
            this.listView1 = new System.Windows.Forms.ListView();
            this.tableLayoutPanel_Main.SuspendLayout();
            this.groupBox_ListView.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel_Main
            // 
            this.tableLayoutPanel_Main.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel_Main.ColumnCount = 2;
            this.tableLayoutPanel_Main.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel_Main.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel_Main.Controls.Add(this.groupBox_ListView, 0, 0);
            this.tableLayoutPanel_Main.Controls.Add(this.groupBox1, 1, 0);
            this.tableLayoutPanel_Main.Controls.Add(this.listView1, 0, 1);
            this.tableLayoutPanel_Main.Location = new System.Drawing.Point(12, 12);
            this.tableLayoutPanel_Main.Name = "tableLayoutPanel_Main";
            this.tableLayoutPanel_Main.RowCount = 2;
            this.tableLayoutPanel_Main.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel_Main.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel_Main.Size = new System.Drawing.Size(633, 596);
            this.tableLayoutPanel_Main.TabIndex = 0;
            // 
            // groupBox_ListView
            // 
            this.groupBox_ListView.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox_ListView.Controls.Add(this.listView_select);
            this.groupBox_ListView.Location = new System.Drawing.Point(3, 3);
            this.groupBox_ListView.Name = "groupBox_ListView";
            this.groupBox_ListView.Size = new System.Drawing.Size(310, 292);
            this.groupBox_ListView.TabIndex = 3;
            this.groupBox_ListView.TabStop = false;
            this.groupBox_ListView.Text = "groupBox_ListView";
            // 
            // listView_select
            // 
            this.listView_select.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.listView_select.CheckBoxes = true;
            this.listView_select.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.None;
            listViewItem1.StateImageIndex = 0;
            this.listView_select.Items.AddRange(new System.Windows.Forms.ListViewItem[] {
            listViewItem1});
            this.listView_select.Location = new System.Drawing.Point(6, 19);
            this.listView_select.Name = "listView_select";
            this.listView_select.Size = new System.Drawing.Size(298, 267);
            this.listView_select.TabIndex = 0;
            this.listView_select.UseCompatibleStateImageBehavior = false;
            this.listView_select.View = System.Windows.Forms.View.Details;
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.Controls.Add(this.checkedListBox_Sample);
            this.groupBox1.Location = new System.Drawing.Point(319, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(311, 292);
            this.groupBox1.TabIndex = 4;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "groupBox_LIstChecked";
            // 
            // checkedListBox_Sample
            // 
            this.checkedListBox_Sample.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.checkedListBox_Sample.CheckOnClick = true;
            this.checkedListBox_Sample.FormattingEnabled = true;
            this.checkedListBox_Sample.HorizontalScrollbar = true;
            this.checkedListBox_Sample.Location = new System.Drawing.Point(6, 18);
            this.checkedListBox_Sample.Name = "checkedListBox_Sample";
            this.checkedListBox_Sample.Size = new System.Drawing.Size(299, 259);
            this.checkedListBox_Sample.TabIndex = 0;
            // 
            // listView1
            // 
            this.listView1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.listView1.Location = new System.Drawing.Point(3, 301);
            this.listView1.Name = "listView1";
            this.listView1.Size = new System.Drawing.Size(310, 292);
            this.listView1.TabIndex = 5;
            this.listView1.UseCompatibleStateImageBehavior = false;
            // 
            // FormSample
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(657, 620);
            this.Controls.Add(this.tableLayoutPanel_Main);
            this.Name = "FormSample";
            this.Text = "Form Sample";
            this.Load += new System.EventHandler(this.FormSample_Load);
            this.tableLayoutPanel_Main.ResumeLayout(false);
            this.groupBox_ListView.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel_Main;
        private System.Windows.Forms.GroupBox groupBox_ListView;
        private System.Windows.Forms.ListView listView_select;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.CheckedListBox checkedListBox_Sample;
        private System.Windows.Forms.ListView listView1;
    }
}

