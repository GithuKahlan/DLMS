namespace DLMS__Driving_License_Management_System.Applications.Local_Driving_License
{
    partial class frmListLocalDrivingLicenseApplication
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmListLocalDrivingLicenseApplication));
            this.txtFilterValue = new System.Windows.Forms.TextBox();
            this.cbFilterBy = new System.Windows.Forms.ComboBox();
            this.lblFilterBy = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dgvLocalDrivingLicenseApplications = new System.Windows.Forms.DataGridView();
            this.cmsApplications = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.showApplicationDetailstoolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.edittoolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.DeleteApplicationtoolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.CancelApplicationtoolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.ScheduleTesttoolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.ScheuleVisionTesttoolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.ScheuleWrittenTesttoolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.ScheuleStreetTesttoolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.issueDrivingLicenseFirstTimetoolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator();
            this.ShowLicensetoolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator6 = new System.Windows.Forms.ToolStripSeparator();
            this.ShowPersonLicenseHistorytoolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.lblRecordsCount = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnAddNewApplication = new System.Windows.Forms.Button();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lblRecords = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLocalDrivingLicenseApplications)).BeginInit();
            this.cmsApplications.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // txtFilterValue
            // 
            this.txtFilterValue.Location = new System.Drawing.Point(393, 303);
            this.txtFilterValue.Margin = new System.Windows.Forms.Padding(5);
            this.txtFilterValue.Multiline = true;
            this.txtFilterValue.Name = "txtFilterValue";
            this.txtFilterValue.Size = new System.Drawing.Size(254, 43);
            this.txtFilterValue.TabIndex = 8;
            this.txtFilterValue.Visible = false;
            this.txtFilterValue.TextChanged += new System.EventHandler(this.txtFilterValue_TextChanged);
            this.txtFilterValue.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtFilterValue_KeyPress);
            // 
            // cbFilterBy
            // 
            this.cbFilterBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbFilterBy.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbFilterBy.FormattingEnabled = true;
            this.cbFilterBy.Items.AddRange(new object[] {
            "None",
            "L.D.L.AppID",
            "National No",
            "Full Name",
            "Status"});
            this.cbFilterBy.Location = new System.Drawing.Point(131, 318);
            this.cbFilterBy.Margin = new System.Windows.Forms.Padding(5);
            this.cbFilterBy.Name = "cbFilterBy";
            this.cbFilterBy.Size = new System.Drawing.Size(243, 28);
            this.cbFilterBy.TabIndex = 7;
            this.cbFilterBy.SelectedIndexChanged += new System.EventHandler(this.cbFilterBy_SelectedIndexChanged);
            // 
            // lblFilterBy
            // 
            this.lblFilterBy.AutoSize = true;
            this.lblFilterBy.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFilterBy.Location = new System.Drawing.Point(23, 321);
            this.lblFilterBy.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lblFilterBy.Name = "lblFilterBy";
            this.lblFilterBy.Size = new System.Drawing.Size(98, 25);
            this.lblFilterBy.TabIndex = 6;
            this.lblFilterBy.Text = "Filter By:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label1.Location = new System.Drawing.Point(519, 238);
            this.label1.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(349, 38);
            this.label1.TabIndex = 9;
            this.label1.Text = "Local Driving License";
            // 
            // dgvLocalDrivingLicenseApplications
            // 
            this.dgvLocalDrivingLicenseApplications.AllowUserToAddRows = false;
            this.dgvLocalDrivingLicenseApplications.AllowUserToDeleteRows = false;
            this.dgvLocalDrivingLicenseApplications.AllowUserToResizeRows = false;
            this.dgvLocalDrivingLicenseApplications.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvLocalDrivingLicenseApplications.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dgvLocalDrivingLicenseApplications.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLocalDrivingLicenseApplications.ContextMenuStrip = this.cmsApplications;
            this.dgvLocalDrivingLicenseApplications.Location = new System.Drawing.Point(28, 361);
            this.dgvLocalDrivingLicenseApplications.Margin = new System.Windows.Forms.Padding(6, 8, 6, 8);
            this.dgvLocalDrivingLicenseApplications.MultiSelect = false;
            this.dgvLocalDrivingLicenseApplications.Name = "dgvLocalDrivingLicenseApplications";
            this.dgvLocalDrivingLicenseApplications.ReadOnly = true;
            this.dgvLocalDrivingLicenseApplications.RowHeadersWidth = 51;
            this.dgvLocalDrivingLicenseApplications.RowTemplate.Height = 24;
            this.dgvLocalDrivingLicenseApplications.Size = new System.Drawing.Size(1469, 345);
            this.dgvLocalDrivingLicenseApplications.TabIndex = 119;
            this.dgvLocalDrivingLicenseApplications.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvLocalDrivingLicenseApplications_CellContentClick);
            // 
            // cmsApplications
            // 
            this.cmsApplications.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmsApplications.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.cmsApplications.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.showApplicationDetailstoolStripMenuItem1,
            this.toolStripSeparator1,
            this.edittoolStripMenuItem1,
            this.DeleteApplicationtoolStripMenuItem1,
            this.toolStripSeparator2,
            this.CancelApplicationtoolStripMenuItem1,
            this.toolStripSeparator3,
            this.ScheduleTesttoolStripMenuItem1,
            this.toolStripSeparator4,
            this.issueDrivingLicenseFirstTimetoolStripMenuItem1,
            this.toolStripSeparator5,
            this.ShowLicensetoolStripMenuItem1,
            this.toolStripSeparator6,
            this.ShowPersonLicenseHistorytoolStripMenuItem1});
            this.cmsApplications.Name = "cmsApplications";
            this.cmsApplications.Size = new System.Drawing.Size(338, 280);
            this.cmsApplications.Opening += new System.ComponentModel.CancelEventHandler(this.cmsApplications_Opening);
            // 
            // showApplicationDetailstoolStripMenuItem1
            // 
            this.showApplicationDetailstoolStripMenuItem1.Image = global::DLMS__Driving_License_Management_System.Properties.Resources.PersonDetails_322;
            this.showApplicationDetailstoolStripMenuItem1.Name = "showApplicationDetailstoolStripMenuItem1";
            this.showApplicationDetailstoolStripMenuItem1.Size = new System.Drawing.Size(337, 30);
            this.showApplicationDetailstoolStripMenuItem1.Text = "Show Application Details";
            this.showApplicationDetailstoolStripMenuItem1.Click += new System.EventHandler(this.showApplicationDetailstoolStripMenuItem1_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(334, 6);
            // 
            // edittoolStripMenuItem1
            // 
            this.edittoolStripMenuItem1.Image = global::DLMS__Driving_License_Management_System.Properties.Resources.edit_325;
            this.edittoolStripMenuItem1.Name = "edittoolStripMenuItem1";
            this.edittoolStripMenuItem1.Size = new System.Drawing.Size(337, 30);
            this.edittoolStripMenuItem1.Text = "Edit Application";
            this.edittoolStripMenuItem1.Click += new System.EventHandler(this.edittoolStripMenuItem1_Click);
            // 
            // DeleteApplicationtoolStripMenuItem1
            // 
            this.DeleteApplicationtoolStripMenuItem1.Image = global::DLMS__Driving_License_Management_System.Properties.Resources.Delete_32_2;
            this.DeleteApplicationtoolStripMenuItem1.Name = "DeleteApplicationtoolStripMenuItem1";
            this.DeleteApplicationtoolStripMenuItem1.Size = new System.Drawing.Size(337, 30);
            this.DeleteApplicationtoolStripMenuItem1.Text = "Delete Application";
            this.DeleteApplicationtoolStripMenuItem1.Click += new System.EventHandler(this.DeleteApplicationtoolStripMenuItem1_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(334, 6);
            // 
            // CancelApplicationtoolStripMenuItem1
            // 
            this.CancelApplicationtoolStripMenuItem1.Image = global::DLMS__Driving_License_Management_System.Properties.Resources.Delete_321;
            this.CancelApplicationtoolStripMenuItem1.Name = "CancelApplicationtoolStripMenuItem1";
            this.CancelApplicationtoolStripMenuItem1.Size = new System.Drawing.Size(337, 30);
            this.CancelApplicationtoolStripMenuItem1.Text = "Cancel Application";
            this.CancelApplicationtoolStripMenuItem1.Click += new System.EventHandler(this.CancelApplicationtoolStripMenuItem1_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(334, 6);
            // 
            // ScheduleTesttoolStripMenuItem1
            // 
            this.ScheduleTesttoolStripMenuItem1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ScheuleVisionTesttoolStripMenuItem1,
            this.ScheuleWrittenTesttoolStripMenuItem1,
            this.ScheuleStreetTesttoolStripMenuItem1});
            this.ScheduleTesttoolStripMenuItem1.Image = global::DLMS__Driving_License_Management_System.Properties.Resources.Schedule_Test_32;
            this.ScheduleTesttoolStripMenuItem1.Name = "ScheduleTesttoolStripMenuItem1";
            this.ScheduleTesttoolStripMenuItem1.Size = new System.Drawing.Size(337, 30);
            this.ScheduleTesttoolStripMenuItem1.Text = "Schedule &Test";
            this.ScheduleTesttoolStripMenuItem1.Click += new System.EventHandler(this.ScheduleTesttoolStripMenuItem1_Click);
            // 
            // ScheuleVisionTesttoolStripMenuItem1
            // 
            this.ScheuleVisionTesttoolStripMenuItem1.Image = global::DLMS__Driving_License_Management_System.Properties.Resources.Vision_Test_32;
            this.ScheuleVisionTesttoolStripMenuItem1.Name = "ScheuleVisionTesttoolStripMenuItem1";
            this.ScheuleVisionTesttoolStripMenuItem1.Size = new System.Drawing.Size(257, 30);
            this.ScheuleVisionTesttoolStripMenuItem1.Text = "Schedule Vision Test";
            this.ScheuleVisionTesttoolStripMenuItem1.Click += new System.EventHandler(this.ScheuleVisionTesttoolStripMenuItem1_Click);
            // 
            // ScheuleWrittenTesttoolStripMenuItem1
            // 
            this.ScheuleWrittenTesttoolStripMenuItem1.Image = global::DLMS__Driving_License_Management_System.Properties.Resources.Written_Test_32;
            this.ScheuleWrittenTesttoolStripMenuItem1.Name = "ScheuleWrittenTesttoolStripMenuItem1";
            this.ScheuleWrittenTesttoolStripMenuItem1.Size = new System.Drawing.Size(257, 30);
            this.ScheuleWrittenTesttoolStripMenuItem1.Text = "Scheule Written Test";
            this.ScheuleWrittenTesttoolStripMenuItem1.Click += new System.EventHandler(this.ScheuleWrittenTesttoolStripMenuItem1_Click);
            // 
            // ScheuleStreetTesttoolStripMenuItem1
            // 
            this.ScheuleStreetTesttoolStripMenuItem1.Image = global::DLMS__Driving_License_Management_System.Properties.Resources.Street_Test_32;
            this.ScheuleStreetTesttoolStripMenuItem1.Name = "ScheuleStreetTesttoolStripMenuItem1";
            this.ScheuleStreetTesttoolStripMenuItem1.Size = new System.Drawing.Size(257, 30);
            this.ScheuleStreetTesttoolStripMenuItem1.Text = "Scheule Street Test";
            this.ScheuleStreetTesttoolStripMenuItem1.Click += new System.EventHandler(this.ScheuleStreetTesttoolStripMenuItem1_Click);
            // 
            // toolStripSeparator4
            // 
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            this.toolStripSeparator4.Size = new System.Drawing.Size(334, 6);
            // 
            // issueDrivingLicenseFirstTimetoolStripMenuItem1
            // 
            this.issueDrivingLicenseFirstTimetoolStripMenuItem1.Image = global::DLMS__Driving_License_Management_System.Properties.Resources.IssueDrivingLicense_32;
            this.issueDrivingLicenseFirstTimetoolStripMenuItem1.Name = "issueDrivingLicenseFirstTimetoolStripMenuItem1";
            this.issueDrivingLicenseFirstTimetoolStripMenuItem1.Size = new System.Drawing.Size(337, 30);
            this.issueDrivingLicenseFirstTimetoolStripMenuItem1.Text = "Issue Driving License(First Time)";
            this.issueDrivingLicenseFirstTimetoolStripMenuItem1.Click += new System.EventHandler(this.issueDrivingLicenseFirstTimetoolStripMenuItem1_Click);
            // 
            // toolStripSeparator5
            // 
            this.toolStripSeparator5.Name = "toolStripSeparator5";
            this.toolStripSeparator5.Size = new System.Drawing.Size(334, 6);
            // 
            // ShowLicensetoolStripMenuItem1
            // 
            this.ShowLicensetoolStripMenuItem1.Image = global::DLMS__Driving_License_Management_System.Properties.Resources.Driver_License_481;
            this.ShowLicensetoolStripMenuItem1.Name = "ShowLicensetoolStripMenuItem1";
            this.ShowLicensetoolStripMenuItem1.Size = new System.Drawing.Size(337, 30);
            this.ShowLicensetoolStripMenuItem1.Text = "Show License";
            this.ShowLicensetoolStripMenuItem1.Click += new System.EventHandler(this.ShowLicensetoolStripMenuItem1_Click);
            // 
            // toolStripSeparator6
            // 
            this.toolStripSeparator6.Name = "toolStripSeparator6";
            this.toolStripSeparator6.Size = new System.Drawing.Size(334, 6);
            // 
            // ShowPersonLicenseHistorytoolStripMenuItem1
            // 
            this.ShowPersonLicenseHistorytoolStripMenuItem1.Image = global::DLMS__Driving_License_Management_System.Properties.Resources.PersonLicenseHistory_32;
            this.ShowPersonLicenseHistorytoolStripMenuItem1.Name = "ShowPersonLicenseHistorytoolStripMenuItem1";
            this.ShowPersonLicenseHistorytoolStripMenuItem1.Size = new System.Drawing.Size(337, 30);
            this.ShowPersonLicenseHistorytoolStripMenuItem1.Text = "Show Person License History ";
            this.ShowPersonLicenseHistorytoolStripMenuItem1.Click += new System.EventHandler(this.ShowPersonLicenseHistorytoolStripMenuItem1_Click);
            // 
            // lblRecordsCount
            // 
            this.lblRecordsCount.AutoSize = true;
            this.lblRecordsCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRecordsCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblRecordsCount.Location = new System.Drawing.Point(229, 1045);
            this.lblRecordsCount.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lblRecordsCount.Name = "lblRecordsCount";
            this.lblRecordsCount.Size = new System.Drawing.Size(48, 25);
            this.lblRecordsCount.TabIndex = 67;
            this.lblRecordsCount.Text = "???";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(31, 1045);
            this.label2.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(116, 25);
            this.label2.TabIndex = 66;
            this.label2.Text = "# Records:";
            // 
            // button1
            // 
            this.button1.AutoEllipsis = true;
            this.button1.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Image = global::DLMS__Driving_License_Management_System.Properties.Resources.Close_328;
            this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button1.Location = new System.Drawing.Point(1362, 707);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(135, 45);
            this.button1.TabIndex = 131;
            this.button1.Text = "Close";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Image = global::DLMS__Driving_License_Management_System.Properties.Resources.New_Application_642;
            this.btnAdd.Location = new System.Drawing.Point(1381, 275);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(88, 75);
            this.btnAdd.TabIndex = 130;
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnClose
            // 
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Image = ((System.Drawing.Image)(resources.GetObject("btnClose.Image")));
            this.btnClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnClose.Location = new System.Drawing.Point(2259, 1041);
            this.btnClose.Margin = new System.Windows.Forms.Padding(5);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(242, 55);
            this.btnClose.TabIndex = 69;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            // 
            // btnAddNewApplication
            // 
            this.btnAddNewApplication.Image = global::DLMS__Driving_License_Management_System.Properties.Resources.New_Application_64;
            this.btnAddNewApplication.Location = new System.Drawing.Point(2309, 288);
            this.btnAddNewApplication.Margin = new System.Windows.Forms.Padding(5);
            this.btnAddNewApplication.Name = "btnAddNewApplication";
            this.btnAddNewApplication.Size = new System.Drawing.Size(172, 131);
            this.btnAddNewApplication.TabIndex = 68;
            this.btnAddNewApplication.UseVisualStyleBackColor = true;
            // 
            // pictureBox2
            // 
            this.pictureBox2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pictureBox2.Image = global::DLMS__Driving_License_Management_System.Properties.Resources.Local_321;
            this.pictureBox2.Location = new System.Drawing.Point(902, 19);
            this.pictureBox2.Margin = new System.Windows.Forms.Padding(5);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(144, 120);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 1;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pictureBox1.Image = global::DLMS__Driving_License_Management_System.Properties.Resources.Applications1;
            this.pictureBox1.Location = new System.Drawing.Point(659, 4);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(5);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(269, 198);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // lblRecords
            // 
            this.lblRecords.AutoSize = true;
            this.lblRecords.Location = new System.Drawing.Point(144, 717);
            this.lblRecords.Name = "lblRecords";
            this.lblRecords.Size = new System.Drawing.Size(36, 25);
            this.lblRecords.TabIndex = 133;
            this.lblRecords.Text = "??";
            this.lblRecords.Click += new System.EventHandler(this.btnRecords_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(42, 717);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(116, 25);
            this.label4.TabIndex = 132;
            this.label4.Text = "# Records:";
            // 
            // frmListLocalDrivingLicenseApplication
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(13F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1585, 753);
            this.Controls.Add(this.lblRecords);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnAddNewApplication);
            this.Controls.Add(this.lblRecordsCount);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dgvLocalDrivingLicenseApplications);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtFilterValue);
            this.Controls.Add(this.cbFilterBy);
            this.Controls.Add(this.lblFilterBy);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.pictureBox1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Margin = new System.Windows.Forms.Padding(5);
            this.Name = "frmListLocalDrivingLicenseApplication";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Local Driving License Application";
            this.Load += new System.EventHandler(this.frmListLocalDrivingLicenseApplication_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLocalDrivingLicenseApplications)).EndInit();
            this.cmsApplications.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.TextBox txtFilterValue;
        private System.Windows.Forms.ComboBox cbFilterBy;
        private System.Windows.Forms.Label lblFilterBy;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgvLocalDrivingLicenseApplications;
        private System.Windows.Forms.Label lblRecordsCount;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnAddNewApplication;
        private System.Windows.Forms.ContextMenuStrip cmsApplications;
        private System.Windows.Forms.ToolStripMenuItem showApplicationDetailstoolStripMenuItem1;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem edittoolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem DeleteApplicationtoolStripMenuItem1;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem CancelApplicationtoolStripMenuItem1;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripMenuItem ScheduleTesttoolStripMenuItem1;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.ToolStripMenuItem issueDrivingLicenseFirstTimetoolStripMenuItem1;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator5;
        private System.Windows.Forms.ToolStripMenuItem ShowLicensetoolStripMenuItem1;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator6;
        private System.Windows.Forms.ToolStripMenuItem ShowPersonLicenseHistorytoolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem ScheuleVisionTesttoolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem ScheuleWrittenTesttoolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem ScheuleStreetTesttoolStripMenuItem1;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label lblRecords;
        private System.Windows.Forms.Label label4;
    }
}