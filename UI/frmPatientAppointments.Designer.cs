namespace UI
{
    partial class frmPatientAppointments
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            pbAppointments = new PictureBox();
            lblTitle = new Label();
            lblSocialID = new Label();
            txtSocialID = new TextBox();
            btnSearch = new Button();
            lblPatientName = new Label();
            dgvAppointments = new DataGridView();
            colAppointmentID = new DataGridViewTextBoxColumn();
            colDate = new DataGridViewTextBoxColumn();
            colTime = new DataGridViewTextBoxColumn();
            colDoctor = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            cmsAppointments = new ContextMenuStrip(components);
            tsmReschedule = new ToolStripMenuItem();
            tsmCancelAppointment = new ToolStripMenuItem();
            tsmComplete = new ToolStripMenuItem();
            lblRecords = new Label();
            lblRecordsCount = new Label();
            btnClose = new Button();
            ((System.ComponentModel.ISupportInitialize)pbAppointments).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvAppointments).BeginInit();
            cmsAppointments.SuspendLayout();
            SuspendLayout();
            //
            // pbAppointments
            //
            pbAppointments.Image = Properties.Resources.Appointments_512;
            pbAppointments.Location = new Point(310, 10);
            pbAppointments.Name = "pbAppointments";
            pbAppointments.Size = new Size(100, 100);
            pbAppointments.SizeMode = PictureBoxSizeMode.Zoom;
            pbAppointments.TabIndex = 0;
            pbAppointments.TabStop = false;
            //
            // lblTitle
            //
            lblTitle.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Red;
            lblTitle.Location = new Point(0, 112);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(720, 38);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Patient Appointments";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblSocialID
            //
            lblSocialID.AutoSize = true;
            lblSocialID.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSocialID.Location = new Point(20, 170);
            lblSocialID.Name = "lblSocialID";
            lblSocialID.Size = new Size(108, 15);
            lblSocialID.TabIndex = 2;
            lblSocialID.Text = "Patient Social ID:";
            //
            // txtSocialID
            //
            txtSocialID.Location = new Point(160, 167);
            txtSocialID.Name = "txtSocialID";
            txtSocialID.Size = new Size(160, 23);
            txtSocialID.TabIndex = 3;
            //
            // btnSearch
            //
            btnSearch.Image = Properties.Resources.Search_30;
            btnSearch.ImageAlign = ContentAlignment.MiddleLeft;
            btnSearch.Location = new Point(330, 161);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(95, 36);
            btnSearch.TabIndex = 4;
            btnSearch.Text = "Search";
            btnSearch.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSearch.UseVisualStyleBackColor = true;
            //
            // lblPatientName
            //
            lblPatientName.AutoSize = true;
            lblPatientName.ForeColor = SystemColors.GrayText;
            lblPatientName.Location = new Point(20, 208);
            lblPatientName.Name = "lblPatientName";
            lblPatientName.Size = new Size(116, 15);
            lblPatientName.TabIndex = 5;
            lblPatientName.Text = "No patient selected";
            //
            // dgvAppointments
            //
            dgvAppointments.AllowUserToAddRows = false;
            dgvAppointments.AllowUserToDeleteRows = false;
            dgvAppointments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAppointments.BackgroundColor = Color.White;
            dgvAppointments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAppointments.Columns.AddRange(new DataGridViewColumn[] { colAppointmentID, colDate, colTime, colDoctor, colStatus });
            dgvAppointments.ContextMenuStrip = cmsAppointments;
            dgvAppointments.Location = new Point(20, 235);
            dgvAppointments.MultiSelect = false;
            dgvAppointments.Name = "dgvAppointments";
            dgvAppointments.ReadOnly = true;
            dgvAppointments.RowHeadersVisible = false;
            dgvAppointments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAppointments.Size = new Size(680, 280);
            dgvAppointments.TabIndex = 6;
            //
            // colAppointmentID
            //
            colAppointmentID.HeaderText = "ID";
            colAppointmentID.Name = "colAppointmentID";
            colAppointmentID.ReadOnly = true;
            colAppointmentID.Visible = false;
            //
            // colDate
            //
            colDate.HeaderText = "Date";
            colDate.Name = "colDate";
            colDate.ReadOnly = true;
            //
            // colTime
            //
            colTime.HeaderText = "Time";
            colTime.Name = "colTime";
            colTime.ReadOnly = true;
            //
            // colDoctor
            //
            colDoctor.HeaderText = "Doctor";
            colDoctor.Name = "colDoctor";
            colDoctor.ReadOnly = true;
            //
            // colStatus
            //
            colStatus.HeaderText = "Status";
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            //
            // cmsAppointments
            //
            cmsAppointments.ImageScalingSize = new Size(24, 24);
            cmsAppointments.Items.AddRange(new ToolStripItem[] { tsmReschedule, tsmCancelAppointment, tsmComplete });
            cmsAppointments.Name = "cmsAppointments";
            cmsAppointments.Size = new Size(200, 94);
            //
            // tsmReschedule
            //
            tsmReschedule.Image = Properties.Resources.Calendar_32;
            tsmReschedule.Name = "tsmReschedule";
            tsmReschedule.Size = new Size(199, 30);
            tsmReschedule.Text = "Reschedule";
            //
            // tsmCancelAppointment
            //
            tsmCancelAppointment.Image = Properties.Resources.Delete_32;
            tsmCancelAppointment.Name = "tsmCancelAppointment";
            tsmCancelAppointment.Size = new Size(199, 30);
            tsmCancelAppointment.Text = "Cancel Appointment";
            //
            // tsmComplete
            //
            tsmComplete.Image = Properties.Resources.Save_32;
            tsmComplete.Name = "tsmComplete";
            tsmComplete.Size = new Size(199, 30);
            tsmComplete.Text = "Mark as Completed";
            //
            // lblRecords
            //
            lblRecords.AutoSize = true;
            lblRecords.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRecords.Location = new Point(20, 538);
            lblRecords.Name = "lblRecords";
            lblRecords.Size = new Size(72, 17);
            lblRecords.TabIndex = 7;
            lblRecords.Text = "# Records:";
            //
            // lblRecordsCount
            //
            lblRecordsCount.AutoSize = true;
            lblRecordsCount.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRecordsCount.Location = new Point(98, 538);
            lblRecordsCount.Name = "lblRecordsCount";
            lblRecordsCount.Size = new Size(15, 17);
            lblRecordsCount.TabIndex = 8;
            lblRecordsCount.Text = "0";
            //
            // btnClose
            //
            btnClose.Image = Properties.Resources.Close_32;
            btnClose.ImageAlign = ContentAlignment.MiddleLeft;
            btnClose.Location = new Point(570, 528);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(130, 40);
            btnClose.TabIndex = 9;
            btnClose.Text = "Close";
            btnClose.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnClose.UseVisualStyleBackColor = true;
            //
            // frmPatientAppointments
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(720, 585);
            Controls.Add(btnClose);
            Controls.Add(lblRecordsCount);
            Controls.Add(lblRecords);
            Controls.Add(dgvAppointments);
            Controls.Add(lblPatientName);
            Controls.Add(btnSearch);
            Controls.Add(txtSocialID);
            Controls.Add(lblSocialID);
            Controls.Add(lblTitle);
            Controls.Add(pbAppointments);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmPatientAppointments";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Patient Appointments";
            ((System.ComponentModel.ISupportInitialize)pbAppointments).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvAppointments).EndInit();
            cmsAppointments.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pbAppointments;
        private Label lblTitle;
        private Label lblSocialID;
        private TextBox txtSocialID;
        private Button btnSearch;
        private Label lblPatientName;
        private DataGridView dgvAppointments;
        private DataGridViewTextBoxColumn colAppointmentID;
        private DataGridViewTextBoxColumn colDate;
        private DataGridViewTextBoxColumn colTime;
        private DataGridViewTextBoxColumn colDoctor;
        private DataGridViewTextBoxColumn colStatus;
        private ContextMenuStrip cmsAppointments;
        private ToolStripMenuItem tsmReschedule;
        private ToolStripMenuItem tsmCancelAppointment;
        private ToolStripMenuItem tsmComplete;
        private Label lblRecords;
        private Label lblRecordsCount;
        private Button btnClose;
    }
}
