namespace UI
{
    partial class frmAddUpdateDoctor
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
            lblTitle = new Label();
            lblDoctorIDCaption = new Label();
            lblDoctorID = new Label();
            lblName = new Label();
            pbName = new PictureBox();
            txtName = new TextBox();
            lblEmail = new Label();
            pbEmail = new PictureBox();
            txtEmail = new TextBox();
            lblPhone = new Label();
            pbPhone = new PictureBox();
            txtPhone = new TextBox();
            lblSocialID = new Label();
            pbSocialID = new PictureBox();
            txtSocialID = new TextBox();
            lblSpecialty = new Label();
            cbSpecialty = new ComboBox();
            lblStartTime = new Label();
            pbStartTime = new PictureBox();
            dtpStartTime = new DateTimePicker();
            lblEndTime = new Label();
            pbEndTime = new PictureBox();
            dtpEndTime = new DateTimePicker();
            lblSessionTime = new Label();
            numSessionTime = new NumericUpDown();
            lblMinutes = new Label();
            btnClose = new Button();
            btnSave = new Button();
            ((System.ComponentModel.ISupportInitialize)pbName).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbEmail).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbPhone).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbSocialID).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbStartTime).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbEndTime).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numSessionTime).BeginInit();
            SuspendLayout();
            //
            // lblTitle
            //
            lblTitle.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Red;
            lblTitle.Location = new Point(0, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(480, 38);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Add New Doctor";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblDoctorIDCaption
            //
            lblDoctorIDCaption.AutoSize = true;
            lblDoctorIDCaption.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDoctorIDCaption.Location = new Point(40, 70);
            lblDoctorIDCaption.Name = "lblDoctorIDCaption";
            lblDoctorIDCaption.Size = new Size(73, 17);
            lblDoctorIDCaption.TabIndex = 1;
            lblDoctorIDCaption.Text = "Doctor ID:";
            //
            // lblDoctorID
            //
            lblDoctorID.AutoSize = true;
            lblDoctorID.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDoctorID.Location = new Point(165, 70);
            lblDoctorID.Name = "lblDoctorID";
            lblDoctorID.Size = new Size(31, 17);
            lblDoctorID.TabIndex = 2;
            lblDoctorID.Text = "N/A";
            //
            // lblName
            //
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblName.Location = new Point(40, 113);
            lblName.Name = "lblName";
            lblName.Size = new Size(43, 15);
            lblName.TabIndex = 3;
            lblName.Text = "Name:";
            //
            // pbName
            //
            pbName.Image = Properties.Resources.Person_32;
            pbName.Location = new Point(130, 108);
            pbName.Name = "pbName";
            pbName.Size = new Size(26, 26);
            pbName.SizeMode = PictureBoxSizeMode.Zoom;
            pbName.TabIndex = 4;
            pbName.TabStop = false;
            //
            // txtName
            //
            txtName.Location = new Point(165, 110);
            txtName.Name = "txtName";
            txtName.Size = new Size(270, 23);
            txtName.TabIndex = 5;
            //
            // lblEmail
            //
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEmail.Location = new Point(40, 158);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(40, 15);
            lblEmail.TabIndex = 6;
            lblEmail.Text = "Email:";
            //
            // pbEmail
            //
            pbEmail.Image = Properties.Resources.Email_32;
            pbEmail.Location = new Point(130, 153);
            pbEmail.Name = "pbEmail";
            pbEmail.Size = new Size(26, 26);
            pbEmail.SizeMode = PictureBoxSizeMode.Zoom;
            pbEmail.TabIndex = 7;
            pbEmail.TabStop = false;
            //
            // txtEmail
            //
            txtEmail.Location = new Point(165, 155);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(270, 23);
            txtEmail.TabIndex = 8;
            //
            // lblPhone
            //
            lblPhone.AutoSize = true;
            lblPhone.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPhone.Location = new Point(40, 203);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(45, 15);
            lblPhone.TabIndex = 9;
            lblPhone.Text = "Phone:";
            //
            // pbPhone
            //
            pbPhone.Image = Properties.Resources.Phone_32;
            pbPhone.Location = new Point(130, 198);
            pbPhone.Name = "pbPhone";
            pbPhone.Size = new Size(26, 26);
            pbPhone.SizeMode = PictureBoxSizeMode.Zoom;
            pbPhone.TabIndex = 10;
            pbPhone.TabStop = false;
            //
            // txtPhone
            //
            txtPhone.Location = new Point(165, 200);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(270, 23);
            txtPhone.TabIndex = 11;
            //
            // lblSocialID
            //
            lblSocialID.AutoSize = true;
            lblSocialID.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSocialID.Location = new Point(40, 248);
            lblSocialID.Name = "lblSocialID";
            lblSocialID.Size = new Size(61, 15);
            lblSocialID.TabIndex = 12;
            lblSocialID.Text = "Social ID:";
            //
            // pbSocialID
            //
            pbSocialID.Image = Properties.Resources.Number_32;
            pbSocialID.Location = new Point(130, 243);
            pbSocialID.Name = "pbSocialID";
            pbSocialID.Size = new Size(26, 26);
            pbSocialID.SizeMode = PictureBoxSizeMode.Zoom;
            pbSocialID.TabIndex = 13;
            pbSocialID.TabStop = false;
            //
            // txtSocialID
            //
            txtSocialID.Location = new Point(165, 245);
            txtSocialID.Name = "txtSocialID";
            txtSocialID.Size = new Size(270, 23);
            txtSocialID.TabIndex = 14;
            //
            // lblSpecialty
            //
            lblSpecialty.AutoSize = true;
            lblSpecialty.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSpecialty.Location = new Point(40, 293);
            lblSpecialty.Name = "lblSpecialty";
            lblSpecialty.Size = new Size(61, 15);
            lblSpecialty.TabIndex = 15;
            lblSpecialty.Text = "Specialty:";
            //
            // cbSpecialty
            //
            cbSpecialty.DropDownStyle = ComboBoxStyle.DropDownList;
            cbSpecialty.FormattingEnabled = true;
            cbSpecialty.Location = new Point(165, 290);
            cbSpecialty.Name = "cbSpecialty";
            cbSpecialty.Size = new Size(270, 23);
            cbSpecialty.TabIndex = 16;
            //
            // lblStartTime
            //
            lblStartTime.AutoSize = true;
            lblStartTime.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStartTime.Location = new Point(40, 338);
            lblStartTime.Name = "lblStartTime";
            lblStartTime.Size = new Size(57, 15);
            lblStartTime.TabIndex = 17;
            lblStartTime.Text = "Starts At:";
            //
            // pbStartTime
            //
            pbStartTime.Image = Properties.Resources.Calendar_32;
            pbStartTime.Location = new Point(130, 333);
            pbStartTime.Name = "pbStartTime";
            pbStartTime.Size = new Size(26, 26);
            pbStartTime.SizeMode = PictureBoxSizeMode.Zoom;
            pbStartTime.TabIndex = 18;
            pbStartTime.TabStop = false;
            //
            // dtpStartTime
            //
            dtpStartTime.CustomFormat = "HH:mm";
            dtpStartTime.Format = DateTimePickerFormat.Custom;
            dtpStartTime.Location = new Point(165, 335);
            dtpStartTime.Name = "dtpStartTime";
            dtpStartTime.ShowUpDown = true;
            dtpStartTime.Size = new Size(100, 23);
            dtpStartTime.TabIndex = 19;
            //
            // lblEndTime
            //
            lblEndTime.AutoSize = true;
            lblEndTime.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEndTime.Location = new Point(40, 383);
            lblEndTime.Name = "lblEndTime";
            lblEndTime.Size = new Size(52, 15);
            lblEndTime.TabIndex = 20;
            lblEndTime.Text = "Ends At:";
            //
            // pbEndTime
            //
            pbEndTime.Image = Properties.Resources.Calendar_32;
            pbEndTime.Location = new Point(130, 378);
            pbEndTime.Name = "pbEndTime";
            pbEndTime.Size = new Size(26, 26);
            pbEndTime.SizeMode = PictureBoxSizeMode.Zoom;
            pbEndTime.TabIndex = 21;
            pbEndTime.TabStop = false;
            //
            // dtpEndTime
            //
            dtpEndTime.CustomFormat = "HH:mm";
            dtpEndTime.Format = DateTimePickerFormat.Custom;
            dtpEndTime.Location = new Point(165, 380);
            dtpEndTime.Name = "dtpEndTime";
            dtpEndTime.ShowUpDown = true;
            dtpEndTime.Size = new Size(100, 23);
            dtpEndTime.TabIndex = 22;
            //
            // lblSessionTime
            //
            lblSessionTime.AutoSize = true;
            lblSessionTime.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSessionTime.Location = new Point(40, 428);
            lblSessionTime.Name = "lblSessionTime";
            lblSessionTime.Size = new Size(51, 15);
            lblSessionTime.TabIndex = 23;
            lblSessionTime.Text = "Session:";
            //
            // numSessionTime
            //
            numSessionTime.Increment = new decimal(new int[] { 5, 0, 0, 0 });
            numSessionTime.Location = new Point(165, 425);
            numSessionTime.Maximum = new decimal(new int[] { 240, 0, 0, 0 });
            numSessionTime.Minimum = new decimal(new int[] { 5, 0, 0, 0 });
            numSessionTime.Name = "numSessionTime";
            numSessionTime.Size = new Size(70, 23);
            numSessionTime.TabIndex = 24;
            numSessionTime.Value = new decimal(new int[] { 30, 0, 0, 0 });
            //
            // lblMinutes
            //
            lblMinutes.AutoSize = true;
            lblMinutes.ForeColor = SystemColors.GrayText;
            lblMinutes.Location = new Point(241, 428);
            lblMinutes.Name = "lblMinutes";
            lblMinutes.Size = new Size(50, 15);
            lblMinutes.TabIndex = 25;
            lblMinutes.Text = "minutes";
            //
            // btnClose
            //
            btnClose.Image = Properties.Resources.Close_32;
            btnClose.ImageAlign = ContentAlignment.MiddleLeft;
            btnClose.Location = new Point(195, 475);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(115, 40);
            btnClose.TabIndex = 27;
            btnClose.Text = "Close";
            btnClose.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnClose.UseVisualStyleBackColor = true;
            //
            // btnSave
            //
            btnSave.Image = Properties.Resources.Save_32;
            btnSave.ImageAlign = ContentAlignment.MiddleLeft;
            btnSave.Location = new Point(320, 475);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(115, 40);
            btnSave.TabIndex = 26;
            btnSave.Text = "Save";
            btnSave.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSave.UseVisualStyleBackColor = true;
            //
            // frmAddUpdateDoctor
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(480, 535);
            Controls.Add(btnSave);
            Controls.Add(btnClose);
            Controls.Add(lblMinutes);
            Controls.Add(numSessionTime);
            Controls.Add(lblSessionTime);
            Controls.Add(dtpEndTime);
            Controls.Add(pbEndTime);
            Controls.Add(lblEndTime);
            Controls.Add(dtpStartTime);
            Controls.Add(pbStartTime);
            Controls.Add(lblStartTime);
            Controls.Add(cbSpecialty);
            Controls.Add(lblSpecialty);
            Controls.Add(txtSocialID);
            Controls.Add(pbSocialID);
            Controls.Add(lblSocialID);
            Controls.Add(txtPhone);
            Controls.Add(pbPhone);
            Controls.Add(lblPhone);
            Controls.Add(txtEmail);
            Controls.Add(pbEmail);
            Controls.Add(lblEmail);
            Controls.Add(txtName);
            Controls.Add(pbName);
            Controls.Add(lblName);
            Controls.Add(lblDoctorID);
            Controls.Add(lblDoctorIDCaption);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmAddUpdateDoctor";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Add / Update Doctor";
            ((System.ComponentModel.ISupportInitialize)pbName).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbEmail).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbPhone).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbSocialID).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbStartTime).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbEndTime).EndInit();
            ((System.ComponentModel.ISupportInitialize)numSessionTime).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblDoctorIDCaption;
        private Label lblDoctorID;
        private Label lblName;
        private PictureBox pbName;
        private TextBox txtName;
        private Label lblEmail;
        private PictureBox pbEmail;
        private TextBox txtEmail;
        private Label lblPhone;
        private PictureBox pbPhone;
        private TextBox txtPhone;
        private Label lblSocialID;
        private PictureBox pbSocialID;
        private TextBox txtSocialID;
        private Label lblSpecialty;
        private ComboBox cbSpecialty;
        private Label lblStartTime;
        private PictureBox pbStartTime;
        private DateTimePicker dtpStartTime;
        private Label lblEndTime;
        private PictureBox pbEndTime;
        private DateTimePicker dtpEndTime;
        private Label lblSessionTime;
        private NumericUpDown numSessionTime;
        private Label lblMinutes;
        private Button btnClose;
        private Button btnSave;
    }
}
