namespace UI
{
    partial class frmReports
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
            pbReports = new PictureBox();
            lblTitle = new Label();
            lblFilterBy = new Label();
            cbFilterBy = new ComboBox();
            dtpDate = new DateTimePicker();
            cbDoctors = new ComboBox();
            cbStatus = new ComboBox();
            lblTotal = new Label();
            lblTotalCount = new Label();
            lblCompleted = new Label();
            lblCompletedCount = new Label();
            lblCancelled = new Label();
            lblCancelledCount = new Label();
            lblUpcoming = new Label();
            lblUpcomingCount = new Label();
            dgvReport = new DataGridView();
            colDate = new DataGridViewTextBoxColumn();
            colTime = new DataGridViewTextBoxColumn();
            colPatient = new DataGridViewTextBoxColumn();
            colDoctor = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            btnClose = new Button();
            ((System.ComponentModel.ISupportInitialize)pbReports).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvReport).BeginInit();
            SuspendLayout();
            //
            // pbReports
            //
            pbReports.Image = Properties.Resources.Appointments_512;
            pbReports.Location = new Point(375, 10);
            pbReports.Name = "pbReports";
            pbReports.Size = new Size(150, 150);
            pbReports.SizeMode = PictureBoxSizeMode.Zoom;
            pbReports.TabIndex = 0;
            pbReports.TabStop = false;
            //
            // lblTitle
            //
            lblTitle.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Red;
            lblTitle.Location = new Point(200, 162);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(500, 38);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Appointment Reports";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblFilterBy
            //
            lblFilterBy.AutoSize = true;
            lblFilterBy.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFilterBy.Location = new Point(12, 222);
            lblFilterBy.Name = "lblFilterBy";
            lblFilterBy.Size = new Size(66, 17);
            lblFilterBy.TabIndex = 2;
            lblFilterBy.Text = "Filter By:";
            //
            // cbFilterBy
            //
            cbFilterBy.DropDownStyle = ComboBoxStyle.DropDownList;
            cbFilterBy.FormattingEnabled = true;
            cbFilterBy.Items.AddRange(new object[] { "None", "Date", "Doctor", "Status" });
            cbFilterBy.Location = new Point(90, 219);
            cbFilterBy.Name = "cbFilterBy";
            cbFilterBy.Size = new Size(150, 23);
            cbFilterBy.TabIndex = 3;
            //
            // dtpDate
            //
            dtpDate.Format = DateTimePickerFormat.Short;
            dtpDate.Location = new Point(250, 219);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(200, 23);
            dtpDate.TabIndex = 4;
            dtpDate.Visible = false;
            //
            // cbDoctors
            //
            cbDoctors.DropDownStyle = ComboBoxStyle.DropDownList;
            cbDoctors.FormattingEnabled = true;
            cbDoctors.Location = new Point(250, 219);
            cbDoctors.Name = "cbDoctors";
            cbDoctors.Size = new Size(200, 23);
            cbDoctors.TabIndex = 5;
            cbDoctors.Visible = false;
            //
            // cbStatus
            //
            cbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cbStatus.FormattingEnabled = true;
            cbStatus.Items.AddRange(new object[] { "Completed", "Cancelled", "Upcoming" });
            cbStatus.Location = new Point(250, 219);
            cbStatus.Name = "cbStatus";
            cbStatus.Size = new Size(200, 23);
            cbStatus.TabIndex = 6;
            cbStatus.Visible = false;
            //
            // lblTotal
            //
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotal.Location = new Point(12, 257);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(42, 17);
            lblTotal.TabIndex = 7;
            lblTotal.Text = "Total:";
            //
            // lblTotalCount
            //
            lblTotalCount.AutoSize = true;
            lblTotalCount.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalCount.Location = new Point(60, 257);
            lblTotalCount.Name = "lblTotalCount";
            lblTotalCount.Size = new Size(15, 17);
            lblTotalCount.TabIndex = 8;
            lblTotalCount.Text = "0";
            //
            // lblCompleted
            //
            lblCompleted.AutoSize = true;
            lblCompleted.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCompleted.Location = new Point(140, 257);
            lblCompleted.Name = "lblCompleted";
            lblCompleted.Size = new Size(78, 17);
            lblCompleted.TabIndex = 9;
            lblCompleted.Text = "Completed:";
            //
            // lblCompletedCount
            //
            lblCompletedCount.AutoSize = true;
            lblCompletedCount.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCompletedCount.ForeColor = Color.ForestGreen;
            lblCompletedCount.Location = new Point(225, 257);
            lblCompletedCount.Name = "lblCompletedCount";
            lblCompletedCount.Size = new Size(15, 17);
            lblCompletedCount.TabIndex = 10;
            lblCompletedCount.Text = "0";
            //
            // lblCancelled
            //
            lblCancelled.AutoSize = true;
            lblCancelled.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCancelled.Location = new Point(300, 257);
            lblCancelled.Name = "lblCancelled";
            lblCancelled.Size = new Size(72, 17);
            lblCancelled.TabIndex = 11;
            lblCancelled.Text = "Cancelled:";
            //
            // lblCancelledCount
            //
            lblCancelledCount.AutoSize = true;
            lblCancelledCount.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCancelledCount.ForeColor = Color.Red;
            lblCancelledCount.Location = new Point(380, 257);
            lblCancelledCount.Name = "lblCancelledCount";
            lblCancelledCount.Size = new Size(15, 17);
            lblCancelledCount.TabIndex = 12;
            lblCancelledCount.Text = "0";
            //
            // lblUpcoming
            //
            lblUpcoming.AutoSize = true;
            lblUpcoming.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUpcoming.Location = new Point(455, 257);
            lblUpcoming.Name = "lblUpcoming";
            lblUpcoming.Size = new Size(72, 17);
            lblUpcoming.TabIndex = 13;
            lblUpcoming.Text = "Upcoming:";
            //
            // lblUpcomingCount
            //
            lblUpcomingCount.AutoSize = true;
            lblUpcomingCount.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUpcomingCount.ForeColor = Color.SteelBlue;
            lblUpcomingCount.Location = new Point(535, 257);
            lblUpcomingCount.Name = "lblUpcomingCount";
            lblUpcomingCount.Size = new Size(15, 17);
            lblUpcomingCount.TabIndex = 14;
            lblUpcomingCount.Text = "0";
            //
            // dgvReport
            //
            dgvReport.AllowUserToAddRows = false;
            dgvReport.AllowUserToDeleteRows = false;
            dgvReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReport.BackgroundColor = Color.White;
            dgvReport.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReport.Columns.AddRange(new DataGridViewColumn[] { colDate, colTime, colPatient, colDoctor, colStatus });
            dgvReport.Location = new Point(12, 285);
            dgvReport.MultiSelect = false;
            dgvReport.Name = "dgvReport";
            dgvReport.ReadOnly = true;
            dgvReport.RowHeadersVisible = false;
            dgvReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReport.Size = new Size(876, 300);
            dgvReport.TabIndex = 15;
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
            // colPatient
            //
            colPatient.HeaderText = "Patient";
            colPatient.Name = "colPatient";
            colPatient.ReadOnly = true;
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
            // btnClose
            //
            btnClose.Image = Properties.Resources.Close_32;
            btnClose.ImageAlign = ContentAlignment.MiddleLeft;
            btnClose.Location = new Point(758, 597);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(130, 40);
            btnClose.TabIndex = 16;
            btnClose.Text = "Close";
            btnClose.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnClose.UseVisualStyleBackColor = true;
            //
            // frmReports
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(900, 650);
            Controls.Add(btnClose);
            Controls.Add(dgvReport);
            Controls.Add(lblUpcomingCount);
            Controls.Add(lblUpcoming);
            Controls.Add(lblCancelledCount);
            Controls.Add(lblCancelled);
            Controls.Add(lblCompletedCount);
            Controls.Add(lblCompleted);
            Controls.Add(lblTotalCount);
            Controls.Add(lblTotal);
            Controls.Add(cbStatus);
            Controls.Add(cbDoctors);
            Controls.Add(dtpDate);
            Controls.Add(cbFilterBy);
            Controls.Add(lblFilterBy);
            Controls.Add(lblTitle);
            Controls.Add(pbReports);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmReports";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Appointment Reports";
            ((System.ComponentModel.ISupportInitialize)pbReports).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvReport).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pbReports;
        private Label lblTitle;
        private Label lblFilterBy;
        private ComboBox cbFilterBy;
        private DateTimePicker dtpDate;
        private ComboBox cbDoctors;
        private ComboBox cbStatus;
        private Label lblTotal;
        private Label lblTotalCount;
        private Label lblCompleted;
        private Label lblCompletedCount;
        private Label lblCancelled;
        private Label lblCancelledCount;
        private Label lblUpcoming;
        private Label lblUpcomingCount;
        private DataGridView dgvReport;
        private DataGridViewTextBoxColumn colDate;
        private DataGridViewTextBoxColumn colTime;
        private DataGridViewTextBoxColumn colPatient;
        private DataGridViewTextBoxColumn colDoctor;
        private DataGridViewTextBoxColumn colStatus;
        private Button btnClose;
    }
}
