namespace FsWeb.WebApp.Elk.WinSetting
{
    partial class WebAppConfigSetting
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
            if (disposing && (this.components != null))
            {
                this.components.Dispose();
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
            this.BaseLayout = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
            this.btn_FsWebUninstall = new System.Windows.Forms.Button();
            this.btn_installFsWebService = new System.Windows.Forms.Button();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.btn_uninstallReg = new System.Windows.Forms.Button();
            this.btn_startService = new System.Windows.Forms.Button();
            this.ConfigSetting = new System.Windows.Forms.TabControl();
            this.webAppConfigTag = new System.Windows.Forms.TabPage();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.label3 = new System.Windows.Forms.Label();
            this.input_Port = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.hostUrlLink = new System.Windows.Forms.LinkLabel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btn_SelectFolder = new System.Windows.Forms.Button();
            this.input_ConfigFolder = new System.Windows.Forms.TextBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btn_AddSsl = new System.Windows.Forms.Button();
            this.input_Host = new System.Windows.Forms.TextBox();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.btn_Install = new System.Windows.Forms.Button();
            this.btn_Save = new System.Windows.Forms.Button();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.settingStatusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.helper_toolTips = new System.Windows.Forms.ToolTip(this.components);
            this.BaseLayout.SuspendLayout();
            this.tableLayoutPanel4.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            this.ConfigSetting.SuspendLayout();
            this.webAppConfigTag.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // BaseLayout
            // 
            this.BaseLayout.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.BaseLayout.ColumnCount = 1;
            this.BaseLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.BaseLayout.Controls.Add(this.tableLayoutPanel4, 0, 3);
            this.BaseLayout.Controls.Add(this.tableLayoutPanel3, 0, 2);
            this.BaseLayout.Controls.Add(this.ConfigSetting, 0, 0);
            this.BaseLayout.Controls.Add(this.tableLayoutPanel1, 0, 1);
            this.BaseLayout.Location = new System.Drawing.Point(12, 12);
            this.BaseLayout.Name = "BaseLayout";
            this.BaseLayout.RowCount = 4;
            this.BaseLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.BaseLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.BaseLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.BaseLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.BaseLayout.Size = new System.Drawing.Size(623, 474);
            this.BaseLayout.TabIndex = 0;
            // 
            // tableLayoutPanel4
            // 
            this.tableLayoutPanel4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel4.ColumnCount = 2;
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel4.Controls.Add(this.btn_FsWebUninstall, 1, 0);
            this.tableLayoutPanel4.Controls.Add(this.btn_installFsWebService, 0, 0);
            this.tableLayoutPanel4.Location = new System.Drawing.Point(3, 416);
            this.tableLayoutPanel4.Name = "tableLayoutPanel4";
            this.tableLayoutPanel4.RowCount = 1;
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel4.Size = new System.Drawing.Size(617, 55);
            this.tableLayoutPanel4.TabIndex = 3;
            // 
            // btn_FsWebUninstall
            // 
            this.btn_FsWebUninstall.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_FsWebUninstall.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btn_FsWebUninstall.Location = new System.Drawing.Point(311, 3);
            this.btn_FsWebUninstall.Name = "btn_FsWebUninstall";
            this.btn_FsWebUninstall.Size = new System.Drawing.Size(303, 49);
            this.btn_FsWebUninstall.TabIndex = 1;
            this.btn_FsWebUninstall.Text = "Uninstall FsWeb Services";
            this.btn_FsWebUninstall.UseVisualStyleBackColor = true;
            this.btn_FsWebUninstall.Click += new System.EventHandler(this.btn_FsWebUninstall_Click);
            // 
            // btn_installFsWebService
            // 
            this.btn_installFsWebService.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_installFsWebService.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btn_installFsWebService.Location = new System.Drawing.Point(3, 3);
            this.btn_installFsWebService.Name = "btn_installFsWebService";
            this.btn_installFsWebService.Size = new System.Drawing.Size(302, 49);
            this.btn_installFsWebService.TabIndex = 0;
            this.btn_installFsWebService.Text = "Install FsWeb Service";
            this.btn_installFsWebService.UseVisualStyleBackColor = true;
            this.btn_installFsWebService.Click += new System.EventHandler(this.btn_installFsWebService_Click);
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel3.ColumnCount = 2;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.Controls.Add(this.btn_uninstallReg, 1, 0);
            this.tableLayoutPanel3.Controls.Add(this.btn_startService, 0, 0);
            this.tableLayoutPanel3.Location = new System.Drawing.Point(3, 355);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 1;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(617, 55);
            this.tableLayoutPanel3.TabIndex = 2;
            // 
            // btn_uninstallReg
            // 
            this.btn_uninstallReg.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_uninstallReg.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btn_uninstallReg.Location = new System.Drawing.Point(311, 3);
            this.btn_uninstallReg.Name = "btn_uninstallReg";
            this.btn_uninstallReg.Size = new System.Drawing.Size(303, 49);
            this.btn_uninstallReg.TabIndex = 1;
            this.btn_uninstallReg.Text = "Uninstall Reg/Service";
            this.btn_uninstallReg.UseVisualStyleBackColor = true;
            this.btn_uninstallReg.Click += new System.EventHandler(this.btn_uninstallReg_Click);
            // 
            // btn_startService
            // 
            this.btn_startService.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_startService.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btn_startService.Location = new System.Drawing.Point(3, 3);
            this.btn_startService.Name = "btn_startService";
            this.btn_startService.Size = new System.Drawing.Size(302, 49);
            this.btn_startService.TabIndex = 0;
            this.btn_startService.Text = "Start WebApp";
            this.btn_startService.UseVisualStyleBackColor = true;
            this.btn_startService.Click += new System.EventHandler(this.btn_startService_Click);
            // 
            // ConfigSetting
            // 
            this.ConfigSetting.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.ConfigSetting.Controls.Add(this.webAppConfigTag);
            this.ConfigSetting.Location = new System.Drawing.Point(3, 3);
            this.ConfigSetting.Name = "ConfigSetting";
            this.ConfigSetting.SelectedIndex = 0;
            this.ConfigSetting.Size = new System.Drawing.Size(617, 278);
            this.ConfigSetting.TabIndex = 0;
            // 
            // webAppConfigTag
            // 
            this.webAppConfigTag.Controls.Add(this.tableLayoutPanel2);
            this.webAppConfigTag.Location = new System.Drawing.Point(4, 22);
            this.webAppConfigTag.Name = "webAppConfigTag";
            this.webAppConfigTag.Padding = new System.Windows.Forms.Padding(3);
            this.webAppConfigTag.Size = new System.Drawing.Size(609, 252);
            this.webAppConfigTag.TabIndex = 0;
            this.webAppConfigTag.Text = "WebApp Setting";
            this.webAppConfigTag.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel2.ColumnCount = 2;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 22.6776F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 77.3224F));
            this.tableLayoutPanel2.Controls.Add(this.label3, 0, 2);
            this.tableLayoutPanel2.Controls.Add(this.input_Port, 1, 1);
            this.tableLayoutPanel2.Controls.Add(this.label2, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.label1, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.hostUrlLink, 1, 3);
            this.tableLayoutPanel2.Controls.Add(this.panel1, 1, 2);
            this.tableLayoutPanel2.Controls.Add(this.panel2, 1, 0);
            this.tableLayoutPanel2.Location = new System.Drawing.Point(6, 6);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 4;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(597, 232);
            this.tableLayoutPanel2.TabIndex = 0;
            // 
            // label3
            // 
            this.label3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label3.Location = new System.Drawing.Point(3, 138);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(129, 13);
            this.label3.TabIndex = 0;
            this.label3.Text = "ConfigFolder:";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // input_Port
            // 
            this.input_Port.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.input_Port.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.input_Port.Location = new System.Drawing.Point(138, 74);
            this.input_Port.Name = "input_Port";
            this.input_Port.Size = new System.Drawing.Size(456, 26);
            this.input_Port.TabIndex = 2;
            this.helper_toolTips.SetToolTip(this.input_Port, "Default Port: 55555");
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label2.Location = new System.Drawing.Point(3, 77);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(129, 20);
            this.label2.TabIndex = 0;
            this.label2.Text = "Port:";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label1.Location = new System.Drawing.Point(3, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(129, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Host:";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.helper_toolTips.SetToolTip(this.label1, "netsh http add urlacl url=http://+:4567/ user=\"NT AUTHORITY\\Network Service\"");
            // 
            // hostUrlLink
            // 
            this.hostUrlLink.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.hostUrlLink.AutoSize = true;
            this.hostUrlLink.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.hostUrlLink.Location = new System.Drawing.Point(138, 191);
            this.hostUrlLink.Name = "hostUrlLink";
            this.hostUrlLink.Size = new System.Drawing.Size(456, 24);
            this.hostUrlLink.TabIndex = 0;
            this.hostUrlLink.TabStop = true;
            this.hostUrlLink.Text = "hostLink";
            this.hostUrlLink.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.hostUrlLink_LinkClicked);
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.Controls.Add(this.btn_SelectFolder);
            this.panel1.Controls.Add(this.input_ConfigFolder);
            this.panel1.Location = new System.Drawing.Point(138, 119);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(456, 52);
            this.panel1.TabIndex = 2;
            // 
            // btn_SelectFolder
            // 
            this.btn_SelectFolder.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_SelectFolder.Location = new System.Drawing.Point(404, 10);
            this.btn_SelectFolder.Name = "btn_SelectFolder";
            this.btn_SelectFolder.Size = new System.Drawing.Size(46, 31);
            this.btn_SelectFolder.TabIndex = 0;
            this.btn_SelectFolder.Text = "...";
            this.helper_toolTips.SetToolTip(this.btn_SelectFolder, "Select Folder");
            this.btn_SelectFolder.UseVisualStyleBackColor = true;
            this.btn_SelectFolder.Click += new System.EventHandler(this.selectFolder_Click);
            // 
            // input_ConfigFolder
            // 
            this.input_ConfigFolder.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.input_ConfigFolder.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.input_ConfigFolder.Location = new System.Drawing.Point(0, 14);
            this.input_ConfigFolder.Name = "input_ConfigFolder";
            this.input_ConfigFolder.Size = new System.Drawing.Size(398, 21);
            this.input_ConfigFolder.TabIndex = 1;
            this.helper_toolTips.SetToolTip(this.input_ConfigFolder, "Select Config File Folder");
            // 
            // panel2
            // 
            this.panel2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel2.AutoSize = true;
            this.panel2.Controls.Add(this.btn_AddSsl);
            this.panel2.Controls.Add(this.input_Host);
            this.panel2.Location = new System.Drawing.Point(138, 3);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(456, 52);
            this.panel2.TabIndex = 1;
            // 
            // btn_AddSsl
            // 
            this.btn_AddSsl.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_AddSsl.Location = new System.Drawing.Point(378, 13);
            this.btn_AddSsl.Name = "btn_AddSsl";
            this.btn_AddSsl.Size = new System.Drawing.Size(75, 32);
            this.btn_AddSsl.TabIndex = 0;
            this.btn_AddSsl.Text = "Add SSL";
            this.btn_AddSsl.UseVisualStyleBackColor = true;
            this.btn_AddSsl.Visible = false;
            this.btn_AddSsl.Click += new System.EventHandler(this.btn_AddSsl_Click);
            // 
            // input_Host
            // 
            this.input_Host.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.input_Host.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.input_Host.Location = new System.Drawing.Point(0, 13);
            this.input_Host.Name = "input_Host";
            this.input_Host.Size = new System.Drawing.Size(372, 26);
            this.input_Host.TabIndex = 0;
            this.helper_toolTips.SetToolTip(this.input_Host, "Host Ip Default: +");
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.btn_Install, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.btn_Save, 0, 0);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(3, 287);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(617, 62);
            this.tableLayoutPanel1.TabIndex = 1;
            // 
            // btn_Install
            // 
            this.btn_Install.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_Install.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btn_Install.Location = new System.Drawing.Point(311, 3);
            this.btn_Install.Name = "btn_Install";
            this.btn_Install.Size = new System.Drawing.Size(303, 56);
            this.btn_Install.TabIndex = 1;
            this.btn_Install.Text = "Install Reg/Service";
            this.btn_Install.UseVisualStyleBackColor = true;
            this.btn_Install.Click += new System.EventHandler(this.btn_Install_Click);
            // 
            // btn_Save
            // 
            this.btn_Save.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_Save.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btn_Save.Location = new System.Drawing.Point(3, 3);
            this.btn_Save.Name = "btn_Save";
            this.btn_Save.Size = new System.Drawing.Size(302, 56);
            this.btn_Save.TabIndex = 0;
            this.btn_Save.Text = "Save Setting";
            this.btn_Save.UseVisualStyleBackColor = true;
            this.btn_Save.Click += new System.EventHandler(this.input_Save_Click);
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.settingStatusLabel});
            this.statusStrip1.Location = new System.Drawing.Point(0, 489);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.RenderMode = System.Windows.Forms.ToolStripRenderMode.Professional;
            this.statusStrip1.Size = new System.Drawing.Size(647, 22);
            this.statusStrip1.TabIndex = 1;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // settingStatusLabel
            // 
            this.settingStatusLabel.Name = "settingStatusLabel";
            this.settingStatusLabel.Size = new System.Drawing.Size(96, 17);
            this.settingStatusLabel.Text = "Web App Setting";
            // 
            // WebAppConfigSetting
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(647, 511);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.BaseLayout);
            this.Name = "WebAppConfigSetting";
            this.Text = "WebApp ELK Config Setting";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.WebAppConfigSetting_FormClosing);
            this.BaseLayout.ResumeLayout(false);
            this.tableLayoutPanel4.ResumeLayout(false);
            this.tableLayoutPanel3.ResumeLayout(false);
            this.ConfigSetting.ResumeLayout(false);
            this.webAppConfigTag.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel BaseLayout;
        private System.Windows.Forms.TabControl ConfigSetting;
        private System.Windows.Forms.TabPage webAppConfigTag;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.TextBox input_Port;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox input_Host;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btn_Save;
        private System.Windows.Forms.LinkLabel hostUrlLink;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel settingStatusLabel;
        private System.Windows.Forms.ToolTip helper_toolTips;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Button btn_Install;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btn_SelectFolder;
        private System.Windows.Forms.TextBox input_ConfigFolder;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel4;
        private System.Windows.Forms.Button btn_FsWebUninstall;
        private System.Windows.Forms.Button btn_installFsWebService;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btn_AddSsl;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.Button btn_uninstallReg;
        private System.Windows.Forms.Button btn_startService;
    }
}