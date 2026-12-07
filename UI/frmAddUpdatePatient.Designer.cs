namespace UI
{
    partial class frmAddUpdatePatient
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
            lblPatientIDCaption = new Label();
            lblPatientID = new Label();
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
            btnClose = new Button();
            btnSave = new Button();
            ((System.ComponentModel.ISupportInitialize)pbName).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbEmail).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbPhone).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbSocialID).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Red;
            lblTitle.Location = new Point(0, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(549, 51);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Add New Patient";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPatientIDCaption
            // 
            lblPatientIDCaption.AutoSize = true;
            lblPatientIDCaption.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPatientIDCaption.Location = new Point(46, 93);
            lblPatientIDCaption.Name = "lblPatientIDCaption";
            lblPatientIDCaption.Size = new Size(95, 23);
            lblPatientIDCaption.TabIndex = 1;
            lblPatientIDCaption.Text = "Patient ID:";
            // 
            // lblPatientID
            // 
            lblPatientID.AutoSize = true;
            lblPatientID.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPatientID.Location = new Point(189, 93);
            lblPatientID.Name = "lblPatientID";
            lblPatientID.Size = new Size(43, 23);
            lblPatientID.TabIndex = 2;
            lblPatientID.Text = "N/A";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblName.Location = new Point(46, 151);
            lblName.Name = "lblName";
            lblName.Size = new Size(55, 20);
            lblName.TabIndex = 3;
            lblName.Text = "Name:";
            // 
            // pbName
            // 
            pbName.Image = Properties.Resources.Person_32;
            pbName.Location = new Point(149, 144);
            pbName.Margin = new Padding(3, 4, 3, 4);
            pbName.Name = "pbName";
            pbName.Size = new Size(30, 35);
            pbName.SizeMode = PictureBoxSizeMode.Zoom;
            pbName.TabIndex = 4;
            pbName.TabStop = false;
            // 
            // txtName
            // 
            txtName.Location = new Point(189, 147);
            txtName.Margin = new Padding(3, 4, 3, 4);
            txtName.Name = "txtName";
            txtName.Size = new Size(308, 27);
            txtName.TabIndex = 5;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEmail.Location = new Point(46, 211);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(51, 20);
            lblEmail.TabIndex = 6;
            lblEmail.Text = "Email:";
            // 
            // pbEmail
            // 
            pbEmail.Image = Properties.Resources.Email_32;
            pbEmail.Location = new Point(149, 204);
            pbEmail.Margin = new Padding(3, 4, 3, 4);
            pbEmail.Name = "pbEmail";
            pbEmail.Size = new Size(30, 35);
            pbEmail.SizeMode = PictureBoxSizeMode.Zoom;
            pbEmail.TabIndex = 7;
            pbEmail.TabStop = false;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(189, 207);
            txtEmail.Margin = new Padding(3, 4, 3, 4);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(308, 27);
            txtEmail.TabIndex = 8;
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPhone.Location = new Point(46, 271);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(57, 20);
            lblPhone.TabIndex = 9;
            lblPhone.Text = "Phone:";
            // 
            // pbPhone
            // 
            pbPhone.Image = Properties.Resources.Phone_32;
            pbPhone.Location = new Point(149, 264);
            pbPhone.Margin = new Padding(3, 4, 3, 4);
            pbPhone.Name = "pbPhone";
            pbPhone.Size = new Size(30, 35);
            pbPhone.SizeMode = PictureBoxSizeMode.Zoom;
            pbPhone.TabIndex = 10;
            pbPhone.TabStop = false;
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(189, 267);
            txtPhone.Margin = new Padding(3, 4, 3, 4);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(308, 27);
            txtPhone.TabIndex = 11;
            // 
            // lblSocialID
            // 
            lblSocialID.AutoSize = true;
            lblSocialID.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSocialID.Location = new Point(46, 331);
            lblSocialID.Name = "lblSocialID";
            lblSocialID.Size = new Size(73, 20);
            lblSocialID.TabIndex = 12;
            lblSocialID.Text = "Social ID:";
            // 
            // pbSocialID
            // 
            pbSocialID.Image = Properties.Resources.Number_32;
            pbSocialID.Location = new Point(149, 324);
            pbSocialID.Margin = new Padding(3, 4, 3, 4);
            pbSocialID.Name = "pbSocialID";
            pbSocialID.Size = new Size(30, 35);
            pbSocialID.SizeMode = PictureBoxSizeMode.Zoom;
            pbSocialID.TabIndex = 13;
            pbSocialID.TabStop = false;
            // 
            // txtSocialID
            // 
            txtSocialID.Location = new Point(189, 327);
            txtSocialID.Margin = new Padding(3, 4, 3, 4);
            txtSocialID.Name = "txtSocialID";
            txtSocialID.Size = new Size(308, 27);
            txtSocialID.TabIndex = 14;
            // 
            // btnClose
            // 
            btnClose.Image = Properties.Resources.Close_32;
            btnClose.ImageAlign = ContentAlignment.MiddleLeft;
            btnClose.Location = new Point(223, 400);
            btnClose.Margin = new Padding(3, 4, 3, 4);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(131, 53);
            btnClose.TabIndex = 16;
            btnClose.Text = "Close";
            btnClose.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnClose.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            btnSave.Image = Properties.Resources.Save_32;
            btnSave.ImageAlign = ContentAlignment.MiddleLeft;
            btnSave.Location = new Point(366, 400);
            btnSave.Margin = new Padding(3, 4, 3, 4);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(131, 53);
            btnSave.TabIndex = 15;
            btnSave.Text = "Save";
            btnSave.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSave.UseVisualStyleBackColor = true;
            // 
            // frmAddUpdatePatient
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(549, 480);
            Controls.Add(btnSave);
            Controls.Add(btnClose);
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
            Controls.Add(lblPatientID);
            Controls.Add(lblPatientIDCaption);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmAddUpdatePatient";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Add / Update Patient";
            Load += frmAddUpdatePatient_Load;
            ((System.ComponentModel.ISupportInitialize)pbName).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbEmail).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbPhone).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbSocialID).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblPatientIDCaption;
        private Label lblPatientID;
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
        private Button btnClose;
        private Button btnSave;
    }
}
