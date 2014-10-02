namespace Foreshow.Pulseway.Plugin.SCOM
{
    partial class ScomHealthStateViewConfig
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
            this.components = new System.ComponentModel.Container();
            this.Settings = new System.Windows.Forms.GroupBox();
            this.btn_scomTestConnection = new System.Windows.Forms.Button();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.input_scomPassword = new System.Windows.Forms.TextBox();
            this.input_scomUsername = new System.Windows.Forms.TextBox();
            this.input_scomDomain = new System.Windows.Forms.TextBox();
            this.ckb_WindowsAuth = new System.Windows.Forms.CheckBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label_scomServer = new System.Windows.Forms.Label();
            this.input_scomServer = new System.Windows.Forms.TextBox();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.btn_Save = new System.Windows.Forms.Button();
            this.input_healthStateList = new System.Windows.Forms.CheckedListBox();
            this.healthStateSelectGroupbox = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.Settings.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.healthStateSelectGroupbox.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // Settings
            // 
            this.Settings.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.Settings.AutoSize = true;
            this.Settings.Controls.Add(this.btn_scomTestConnection);
            this.Settings.Controls.Add(this.groupBox3);
            this.Settings.Controls.Add(this.groupBox2);
            this.Settings.Location = new System.Drawing.Point(3, 3);
            this.Settings.Name = "Settings";
            this.Settings.Size = new System.Drawing.Size(728, 233);
            this.Settings.TabIndex = 0;
            this.Settings.TabStop = false;
            this.Settings.Text = "SCOM Connection Settings";
            // 
            // btn_scomTestConnection
            // 
            this.btn_scomTestConnection.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_scomTestConnection.Location = new System.Drawing.Point(126, 199);
            this.btn_scomTestConnection.Name = "btn_scomTestConnection";
            this.btn_scomTestConnection.Size = new System.Drawing.Size(579, 29);
            this.btn_scomTestConnection.TabIndex = 2;
            this.btn_scomTestConnection.Text = "Test Connection";
            this.btn_scomTestConnection.UseVisualStyleBackColor = true;
            this.btn_scomTestConnection.Click += new System.EventHandler(this.btn_scomTestConnection_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox3.Controls.Add(this.label3);
            this.groupBox3.Controls.Add(this.label2);
            this.groupBox3.Controls.Add(this.label1);
            this.groupBox3.Controls.Add(this.input_scomPassword);
            this.groupBox3.Controls.Add(this.input_scomUsername);
            this.groupBox3.Controls.Add(this.input_scomDomain);
            this.groupBox3.Controls.Add(this.ckb_WindowsAuth);
            this.groupBox3.Location = new System.Drawing.Point(15, 71);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(696, 122);
            this.groupBox3.TabIndex = 1;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Authentication";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(6, 97);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(56, 13);
            this.label3.TabIndex = 6;
            this.label3.Text = "Password:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 74);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(58, 13);
            this.label2.TabIndex = 5;
            this.label2.Text = "Username:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 47);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(46, 13);
            this.label1.TabIndex = 4;
            this.label1.Text = "Domain:";
            // 
            // input_scomPassword
            // 
            this.input_scomPassword.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.input_scomPassword.Location = new System.Drawing.Point(111, 94);
            this.input_scomPassword.Name = "input_scomPassword";
            this.input_scomPassword.PasswordChar = '*';
            this.input_scomPassword.ReadOnly = true;
            this.input_scomPassword.Size = new System.Drawing.Size(579, 20);
            this.input_scomPassword.TabIndex = 3;
            this.input_scomPassword.UseSystemPasswordChar = true;
            // 
            // input_scomUsername
            // 
            this.input_scomUsername.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.input_scomUsername.Location = new System.Drawing.Point(111, 71);
            this.input_scomUsername.Name = "input_scomUsername";
            this.input_scomUsername.ReadOnly = true;
            this.input_scomUsername.Size = new System.Drawing.Size(579, 20);
            this.input_scomUsername.TabIndex = 2;
            // 
            // input_scomDomain
            // 
            this.input_scomDomain.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.input_scomDomain.Location = new System.Drawing.Point(111, 44);
            this.input_scomDomain.Name = "input_scomDomain";
            this.input_scomDomain.ReadOnly = true;
            this.input_scomDomain.Size = new System.Drawing.Size(579, 20);
            this.input_scomDomain.TabIndex = 1;
            // 
            // ckb_WindowsAuth
            // 
            this.ckb_WindowsAuth.AutoSize = true;
            this.ckb_WindowsAuth.Checked = true;
            this.ckb_WindowsAuth.CheckState = System.Windows.Forms.CheckState.Checked;
            this.ckb_WindowsAuth.Location = new System.Drawing.Point(111, 20);
            this.ckb_WindowsAuth.Name = "ckb_WindowsAuth";
            this.ckb_WindowsAuth.Size = new System.Drawing.Size(163, 17);
            this.ckb_WindowsAuth.TabIndex = 0;
            this.ckb_WindowsAuth.Text = "Use Windows Authentication";
            this.ckb_WindowsAuth.UseVisualStyleBackColor = true;
            this.ckb_WindowsAuth.CheckedChanged += new System.EventHandler(this.ckb_WindowsAuth_CheckedChanged);
            // 
            // groupBox2
            // 
            this.groupBox2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox2.Controls.Add(this.label_scomServer);
            this.groupBox2.Controls.Add(this.input_scomServer);
            this.groupBox2.Location = new System.Drawing.Point(15, 14);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(696, 51);
            this.groupBox2.TabIndex = 0;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Management Server";
            // 
            // label_scomServer
            // 
            this.label_scomServer.AutoSize = true;
            this.label_scomServer.Location = new System.Drawing.Point(6, 23);
            this.label_scomServer.Name = "label_scomServer";
            this.label_scomServer.Size = new System.Drawing.Size(70, 13);
            this.label_scomServer.TabIndex = 1;
            this.label_scomServer.Text = "Server name:";
            // 
            // input_scomServer
            // 
            this.input_scomServer.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.input_scomServer.Location = new System.Drawing.Point(111, 20);
            this.input_scomServer.Name = "input_scomServer";
            this.input_scomServer.Size = new System.Drawing.Size(579, 20);
            this.input_scomServer.TabIndex = 0;
            this.input_scomServer.Text = "localhost";
            // 
            // btn_Save
            // 
            this.btn_Save.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_Save.Location = new System.Drawing.Point(3, 549);
            this.btn_Save.Name = "btn_Save";
            this.btn_Save.Size = new System.Drawing.Size(728, 34);
            this.btn_Save.TabIndex = 1;
            this.btn_Save.Text = "Save Setting";
            this.btn_Save.UseVisualStyleBackColor = true;
            this.btn_Save.Click += new System.EventHandler(this.btn_Save_Click);
            // 
            // input_healthStateList
            // 
            this.input_healthStateList.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.input_healthStateList.FormattingEnabled = true;
            this.input_healthStateList.Location = new System.Drawing.Point(12, 19);
            this.input_healthStateList.Name = "input_healthStateList";
            this.input_healthStateList.Size = new System.Drawing.Size(699, 274);
            this.input_healthStateList.TabIndex = 3;
            // 
            // healthStateSelectGroupbox
            // 
            this.healthStateSelectGroupbox.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.healthStateSelectGroupbox.Controls.Add(this.input_healthStateList);
            this.healthStateSelectGroupbox.Location = new System.Drawing.Point(3, 242);
            this.healthStateSelectGroupbox.Name = "healthStateSelectGroupbox";
            this.healthStateSelectGroupbox.Size = new System.Drawing.Size(728, 297);
            this.healthStateSelectGroupbox.TabIndex = 4;
            this.healthStateSelectGroupbox.TabStop = false;
            this.healthStateSelectGroupbox.Text = "Health State to Display";
            this.healthStateSelectGroupbox.Visible = false;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel1.Controls.Add(this.Settings, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.btn_Save, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.healthStateSelectGroupbox, 0, 1);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(12, 12);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 3;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 239F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(734, 590);
            this.tableLayoutPanel1.TabIndex = 5;
            // 
            // ScomHealthStateViewConfig
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(753, 614);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "ScomHealthStateViewConfig";
            this.Text = "Scom Setting";
            this.Load += new System.EventHandler(this.ScomHealthStateViewConfig_Load);
            this.Settings.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.healthStateSelectGroupbox.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox Settings;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label_scomServer;
        private System.Windows.Forms.TextBox input_scomServer;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox input_scomPassword;
        private System.Windows.Forms.TextBox input_scomUsername;
        private System.Windows.Forms.TextBox input_scomDomain;
        private System.Windows.Forms.CheckBox ckb_WindowsAuth;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.Button btn_scomTestConnection;
        private System.Windows.Forms.Button btn_Save;
        private System.Windows.Forms.CheckedListBox input_healthStateList;
        private System.Windows.Forms.GroupBox healthStateSelectGroupbox;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
    }
}