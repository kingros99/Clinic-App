namespace UI
{
    partial class frmManagePatients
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
            pbPatients = new PictureBox();
            lblTitle = new Label();
            lblFilterBy = new Label();
            cbFilterBy = new ComboBox();
            txtFilterValue = new TextBox();
            btnAddNewPatient = new Button();
            dgvPatients = new DataGridView();
            cmsPatients = new ContextMenuStrip(components);
            tsmEdit = new ToolStripMenuItem();
            tsmDelete = new ToolStripMenuItem();
            lblRecords = new Label();
            lblRecordsCount = new Label();
            btnClose = new Button();
            ((System.ComponentModel.ISupportInitialize)pbPatients).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvPatients).BeginInit();
            cmsPatients.SuspendLayout();
            SuspendLayout();
            //
            // pbPatients
            //
            pbPatients.Image = Properties.Resources.People_400;
            pbPatients.Location = new Point(375, 10);
            pbPatients.Name = "pbPatients";
            pbPatients.Size = new Size(150, 150);
            pbPatients.SizeMode = PictureBoxSizeMode.Zoom;
            pbPatients.TabIndex = 0;
            pbPatients.TabStop = false;
            //
            // lblTitle
            //
            lblTitle.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Red;
            lblTitle.Location = new Point(200, 162);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(500, 38);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Manage Patients";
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
            cbFilterBy.Items.AddRange(new object[] { "None", "Patient ID", "Name", "Social ID" });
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
            // btnAddNewPatient
            //
            btnAddNewPatient.Image = Properties.Resources.AddPerson_40;
            btnAddNewPatient.Location = new Point(810, 200);
            btnAddNewPatient.Name = "btnAddNewPatient";
            btnAddNewPatient.Size = new Size(78, 46);
            btnAddNewPatient.TabIndex = 5;
            btnAddNewPatient.UseVisualStyleBackColor = true;
            //
            // dgvPatients
            //
            dgvPatients.AllowUserToAddRows = false;
            dgvPatients.AllowUserToDeleteRows = false;
            dgvPatients.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPatients.BackgroundColor = Color.White;
            dgvPatients.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPatients.ContextMenuStrip = cmsPatients;
            dgvPatients.Location = new Point(12, 252);
            dgvPatients.MultiSelect = false;
            dgvPatients.Name = "dgvPatients";
            dgvPatients.ReadOnly = true;
            dgvPatients.RowHeadersVisible = false;
            dgvPatients.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPatients.Size = new Size(876, 300);
            dgvPatients.TabIndex = 6;
            //
            // cmsPatients
            //
            cmsPatients.ImageScalingSize = new Size(24, 24);
            cmsPatients.Items.AddRange(new ToolStripItem[] { tsmEdit, tsmDelete });
            cmsPatients.Name = "cmsPatients";
            cmsPatients.Size = new Size(200, 64);
            //
            // tsmEdit
            //
            tsmEdit.Image = Properties.Resources.Edit_32;
            tsmEdit.Name = "tsmEdit";
            tsmEdit.Size = new Size(199, 30);
            tsmEdit.Text = "Edit";
            //
            // tsmDelete
            //
            tsmDelete.Image = Properties.Resources.Delete_32;
            tsmDelete.Name = "tsmDelete";
            tsmDelete.Size = new Size(199, 30);
            tsmDelete.Text = "Delete";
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
            // frmManagePatients
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(900, 615);
            Controls.Add(btnClose);
            Controls.Add(lblRecordsCount);
            Controls.Add(lblRecords);
            Controls.Add(dgvPatients);
            Controls.Add(btnAddNewPatient);
            Controls.Add(txtFilterValue);
            Controls.Add(cbFilterBy);
            Controls.Add(lblFilterBy);
            Controls.Add(lblTitle);
            Controls.Add(pbPatients);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmManagePatients";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Manage Patients";
            ((System.ComponentModel.ISupportInitialize)pbPatients).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvPatients).EndInit();
            cmsPatients.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pbPatients;
        private Label lblTitle;
        private Label lblFilterBy;
        private ComboBox cbFilterBy;
        private TextBox txtFilterValue;
        private Button btnAddNewPatient;
        private DataGridView dgvPatients;
        private ContextMenuStrip cmsPatients;
        private ToolStripMenuItem tsmEdit;
        private ToolStripMenuItem tsmDelete;
        private Label lblRecords;
        private Label lblRecordsCount;
        private Button btnClose;
    }
}
