namespace UI
{
    partial class frmWaitingList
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
            pbWaitingList = new PictureBox();
            lblTitle = new Label();
            lblDoctorName = new Label();
            dgvWaitingList = new DataGridView();
            colNumber = new DataGridViewTextBoxColumn();
            colPatient = new DataGridViewTextBoxColumn();
            colSocialID = new DataGridViewTextBoxColumn();
            colJoinedAt = new DataGridViewTextBoxColumn();
            lblRecords = new Label();
            lblRecordsCount = new Label();
            btnClose = new Button();
            ((System.ComponentModel.ISupportInitialize)pbWaitingList).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvWaitingList).BeginInit();
            SuspendLayout();
            //
            // pbWaitingList
            //
            pbWaitingList.Image = Properties.Resources.Appointments_512;
            pbWaitingList.Location = new Point(310, 10);
            pbWaitingList.Name = "pbWaitingList";
            pbWaitingList.Size = new Size(100, 100);
            pbWaitingList.SizeMode = PictureBoxSizeMode.Zoom;
            pbWaitingList.TabIndex = 0;
            pbWaitingList.TabStop = false;
            //
            // lblTitle
            //
            lblTitle.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Red;
            lblTitle.Location = new Point(0, 112);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(720, 38);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Today's Waiting List";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblDoctorName
            //
            lblDoctorName.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDoctorName.Location = new Point(0, 152);
            lblDoctorName.Name = "lblDoctorName";
            lblDoctorName.Size = new Size(720, 28);
            lblDoctorName.TabIndex = 2;
            lblDoctorName.Text = "Doctor";
            lblDoctorName.TextAlign = ContentAlignment.MiddleCenter;
            //
            // dgvWaitingList
            //
            dgvWaitingList.AllowUserToAddRows = false;
            dgvWaitingList.AllowUserToDeleteRows = false;
            dgvWaitingList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvWaitingList.BackgroundColor = Color.White;
            dgvWaitingList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvWaitingList.Columns.AddRange(new DataGridViewColumn[] { colNumber, colPatient, colSocialID, colJoinedAt });
            dgvWaitingList.Location = new Point(20, 195);
            dgvWaitingList.MultiSelect = false;
            dgvWaitingList.Name = "dgvWaitingList";
            dgvWaitingList.ReadOnly = true;
            dgvWaitingList.RowHeadersVisible = false;
            dgvWaitingList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvWaitingList.Size = new Size(680, 270);
            dgvWaitingList.TabIndex = 3;
            //
            // colNumber
            //
            colNumber.FillWeight = 30F;
            colNumber.HeaderText = "#";
            colNumber.Name = "colNumber";
            colNumber.ReadOnly = true;
            //
            // colPatient
            //
            colPatient.HeaderText = "Patient";
            colPatient.Name = "colPatient";
            colPatient.ReadOnly = true;
            //
            // colSocialID
            //
            colSocialID.HeaderText = "Social ID";
            colSocialID.Name = "colSocialID";
            colSocialID.ReadOnly = true;
            //
            // colJoinedAt
            //
            colJoinedAt.HeaderText = "Joined At";
            colJoinedAt.Name = "colJoinedAt";
            colJoinedAt.ReadOnly = true;
            //
            // lblRecords
            //
            lblRecords.AutoSize = true;
            lblRecords.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRecords.Location = new Point(20, 488);
            lblRecords.Name = "lblRecords";
            lblRecords.Size = new Size(72, 17);
            lblRecords.TabIndex = 4;
            lblRecords.Text = "# Records:";
            //
            // lblRecordsCount
            //
            lblRecordsCount.AutoSize = true;
            lblRecordsCount.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRecordsCount.Location = new Point(98, 488);
            lblRecordsCount.Name = "lblRecordsCount";
            lblRecordsCount.Size = new Size(15, 17);
            lblRecordsCount.TabIndex = 5;
            lblRecordsCount.Text = "0";
            //
            // btnClose
            //
            btnClose.Image = Properties.Resources.Close_32;
            btnClose.ImageAlign = ContentAlignment.MiddleLeft;
            btnClose.Location = new Point(570, 478);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(130, 40);
            btnClose.TabIndex = 6;
            btnClose.Text = "Close";
            btnClose.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnClose.UseVisualStyleBackColor = true;
            //
            // frmWaitingList
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(720, 535);
            Controls.Add(btnClose);
            Controls.Add(lblRecordsCount);
            Controls.Add(lblRecords);
            Controls.Add(dgvWaitingList);
            Controls.Add(lblDoctorName);
            Controls.Add(lblTitle);
            Controls.Add(pbWaitingList);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmWaitingList";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Waiting List";
            ((System.ComponentModel.ISupportInitialize)pbWaitingList).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvWaitingList).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pbWaitingList;
        private Label lblTitle;
        private Label lblDoctorName;
        private DataGridView dgvWaitingList;
        private DataGridViewTextBoxColumn colNumber;
        private DataGridViewTextBoxColumn colPatient;
        private DataGridViewTextBoxColumn colSocialID;
        private DataGridViewTextBoxColumn colJoinedAt;
        private Label lblRecords;
        private Label lblRecordsCount;
        private Button btnClose;
    }
}
