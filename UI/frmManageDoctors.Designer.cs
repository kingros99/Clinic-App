namespace UI
{
    partial class frmManageDoctors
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
            pbDoctors = new PictureBox();
            lblTitle = new Label();
            lblFilterBy = new Label();
            cbFilterBy = new ComboBox();
            txtFilterValue = new TextBox();
            btnAddNewDoctor = new Button();
            dgvDoctors = new DataGridView();
            cmsDoctors = new ContextMenuStrip(components);
            tsmEdit = new ToolStripMenuItem();
            tsmDelete = new ToolStripMenuItem();
            tsmWaitingList = new ToolStripMenuItem();
            lblRecords = new Label();
            lblRecordsCount = new Label();
            btnClose = new Button();
            ((System.ComponentModel.ISupportInitialize)pbDoctors).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvDoctors).BeginInit();
            cmsDoctors.SuspendLayout();
            SuspendLayout();
            //
            // pbDoctors
            //
            pbDoctors.Image = Properties.Resources.Users_400;
            pbDoctors.Location = new Point(375, 10);
            pbDoctors.Name = "pbDoctors";
            pbDoctors.Size = new Size(150, 150);
            pbDoctors.SizeMode = PictureBoxSizeMode.Zoom;
            pbDoctors.TabIndex = 0;
            pbDoctors.TabStop = false;
            //
            // lblTitle
            //
            lblTitle.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Red;
            lblTitle.Location = new Point(200, 162);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(500, 38);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Manage Doctors";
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
            cbFilterBy.Items.AddRange(new object[] { "None", "Doctor ID", "Name", "Specialty", "Social ID" });
            cbFilterBy.Location = new Point(90, 219);
            cbFilterBy.Name = "cbFilterBy";
            cbFilterBy.Size = new Size(150, 23);
            cbFilterBy.TabIndex = 3;
            //
            // txtFilterValue
            //
            txtFilterValue.Location = new Point(250, 219);
            txtFilterValue.Name = "txtFilterValue";
            txtFilterValue.Size = new Size(200, 23);
            txtFilterValue.TabIndex = 4;
            //
            // btnAddNewDoctor
            //
            btnAddNewDoctor.Image = Properties.Resources.AddPerson_40;
            btnAddNewDoctor.Location = new Point(810, 200);
            btnAddNewDoctor.Name = "btnAddNewDoctor";
            btnAddNewDoctor.Size = new Size(78, 46);
            btnAddNewDoctor.TabIndex = 5;
            btnAddNewDoctor.UseVisualStyleBackColor = true;
            //
            // dgvDoctors
            //
            dgvDoctors.AllowUserToAddRows = false;
            dgvDoctors.AllowUserToDeleteRows = false;
            dgvDoctors.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDoctors.BackgroundColor = Color.White;
            dgvDoctors.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDoctors.ContextMenuStrip = cmsDoctors;
            dgvDoctors.Location = new Point(12, 252);
            dgvDoctors.MultiSelect = false;
            dgvDoctors.Name = "dgvDoctors";
            dgvDoctors.ReadOnly = true;
            dgvDoctors.RowHeadersVisible = false;
            dgvDoctors.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDoctors.Size = new Size(876, 300);
            dgvDoctors.TabIndex = 6;
            //
            // cmsDoctors
            //
            cmsDoctors.ImageScalingSize = new Size(24, 24);
            cmsDoctors.Items.AddRange(new ToolStripItem[] { tsmEdit, tsmDelete, tsmWaitingList });
            cmsDoctors.Name = "cmsDoctors";
            cmsDoctors.Size = new Size(190, 94);
            //
            // tsmEdit
            //
            tsmEdit.Image = Properties.Resources.Edit_32;
            tsmEdit.Name = "tsmEdit";
            tsmEdit.Size = new Size(119, 30);
            tsmEdit.Text = "Edit";
            //
            // tsmDelete
            //
            tsmDelete.Image = Properties.Resources.Delete_32;
            tsmDelete.Name = "tsmDelete";
            tsmDelete.Size = new Size(119, 30);
            tsmDelete.Text = "Delete";
            //
            // tsmWaitingList
            //
            tsmWaitingList.Image = Properties.Resources.Calendar_32;
            tsmWaitingList.Name = "tsmWaitingList";
            tsmWaitingList.Size = new Size(189, 30);
            tsmWaitingList.Text = "Show Waiting List";
            //
            // lblRecords
            //
            lblRecords.AutoSize = true;
            lblRecords.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRecords.Location = new Point(12, 572);
            lblRecords.Name = "lblRecords";
            lblRecords.Size = new Size(72, 17);
            lblRecords.TabIndex = 7;
            lblRecords.Text = "# Records:";
            //
            // lblRecordsCount
            //
            lblRecordsCount.AutoSize = true;
            lblRecordsCount.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRecordsCount.Location = new Point(90, 572);
            lblRecordsCount.Name = "lblRecordsCount";
            lblRecordsCount.Size = new Size(15, 17);
            lblRecordsCount.TabIndex = 8;
            lblRecordsCount.Text = "0";
            //
            // btnClose
            //
            btnClose.Image = Properties.Resources.Close_32;
            btnClose.ImageAlign = ContentAlignment.MiddleLeft;
            btnClose.Location = new Point(758, 562);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(130, 40);
            btnClose.TabIndex = 9;
            btnClose.Text = "Close";
            btnClose.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnClose.UseVisualStyleBackColor = true;
            //
            // frmManageDoctors
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(900, 615);
            Controls.Add(btnClose);
            Controls.Add(lblRecordsCount);
            Controls.Add(lblRecords);
            Controls.Add(dgvDoctors);
            Controls.Add(btnAddNewDoctor);
            Controls.Add(txtFilterValue);
            Controls.Add(cbFilterBy);
            Controls.Add(lblFilterBy);
            Controls.Add(lblTitle);
            Controls.Add(pbDoctors);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmManageDoctors";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Manage Doctors";
            ((System.ComponentModel.ISupportInitialize)pbDoctors).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvDoctors).EndInit();
            cmsDoctors.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pbDoctors;
        private Label lblTitle;
        private Label lblFilterBy;
        private ComboBox cbFilterBy;
        private TextBox txtFilterValue;
        private Button btnAddNewDoctor;
        private DataGridView dgvDoctors;
        private ContextMenuStrip cmsDoctors;
        private ToolStripMenuItem tsmEdit;
        private ToolStripMenuItem tsmDelete;
        private ToolStripMenuItem tsmWaitingList;
        private Label lblRecords;
        private Label lblRecordsCount;
        private Button btnClose;
    }
}
