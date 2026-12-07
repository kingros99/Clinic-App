namespace UI
{
    partial class frmBookAppointment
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
            pbBook = new PictureBox();
            lblTitle = new Label();
            lblSocialID = new Label();
            txtSocialID = new TextBox();
            btnSearchPatient = new Button();
            btnNewPatient = new Button();
            lblPatientName = new Label();
            lblDoctor = new Label();
            cbDoctors = new ComboBox();
            lblDate = new Label();
            dtpDate = new DateTimePicker();
            lblSlots = new Label();
            lstSlots = new ListBox();
            btnBook = new Button();
            btnClose = new Button();
            lblNoSlots = new Label();
            btnJoinWaitingList = new Button();
            ((System.ComponentModel.ISupportInitialize)pbBook).BeginInit();
            SuspendLayout();
            //
            // pbBook
            //
            pbBook.Image = Properties.Resources.Appointments_512;
            pbBook.Location = new Point(250, 10);
            pbBook.Name = "pbBook";
            pbBook.Size = new Size(100, 100);
            pbBook.SizeMode = PictureBoxSizeMode.Zoom;
            pbBook.TabIndex = 0;
            pbBook.TabStop = false;
            //
            // lblTitle
            //
            lblTitle.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Red;
            lblTitle.Location = new Point(0, 112);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(600, 38);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Book Appointment";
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
            // btnSearchPatient
            //
            btnSearchPatient.Image = Properties.Resources.Search_30;
            btnSearchPatient.ImageAlign = ContentAlignment.MiddleLeft;
            btnSearchPatient.Location = new Point(330, 161);
            btnSearchPatient.Name = "btnSearchPatient";
            btnSearchPatient.Size = new Size(95, 36);
            btnSearchPatient.TabIndex = 4;
            btnSearchPatient.Text = "Search";
            btnSearchPatient.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSearchPatient.UseVisualStyleBackColor = true;
            //
            // btnNewPatient
            //
            btnNewPatient.Image = Properties.Resources.AddPerson_40;
            btnNewPatient.ImageAlign = ContentAlignment.MiddleLeft;
            btnNewPatient.Location = new Point(431, 158);
            btnNewPatient.Name = "btnNewPatient";
            btnNewPatient.Size = new Size(140, 42);
            btnNewPatient.TabIndex = 5;
            btnNewPatient.Text = "New Patient";
            btnNewPatient.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnNewPatient.UseVisualStyleBackColor = true;
            //
            // lblPatientName
            //
            lblPatientName.AutoSize = true;
            lblPatientName.ForeColor = SystemColors.GrayText;
            lblPatientName.Location = new Point(160, 205);
            lblPatientName.Name = "lblPatientName";
            lblPatientName.Size = new Size(116, 15);
            lblPatientName.TabIndex = 6;
            lblPatientName.Text = "No patient selected";
            //
            // lblDoctor
            //
            lblDoctor.AutoSize = true;
            lblDoctor.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDoctor.Location = new Point(20, 238);
            lblDoctor.Name = "lblDoctor";
            lblDoctor.Size = new Size(47, 15);
            lblDoctor.TabIndex = 7;
            lblDoctor.Text = "Doctor:";
            //
            // cbDoctors
            //
            cbDoctors.DropDownStyle = ComboBoxStyle.DropDownList;
            cbDoctors.FormattingEnabled = true;
            cbDoctors.Location = new Point(160, 235);
            cbDoctors.Name = "cbDoctors";
            cbDoctors.Size = new Size(265, 23);
            cbDoctors.TabIndex = 8;
            //
            // lblDate
            //
            lblDate.AutoSize = true;
            lblDate.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDate.Location = new Point(20, 278);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(35, 15);
            lblDate.TabIndex = 9;
            lblDate.Text = "Date:";
            //
            // dtpDate
            //
            dtpDate.Format = DateTimePickerFormat.Short;
            dtpDate.Location = new Point(160, 275);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(160, 23);
            dtpDate.TabIndex = 10;
            //
            // lblSlots
            //
            lblSlots.AutoSize = true;
            lblSlots.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSlots.Location = new Point(20, 318);
            lblSlots.Name = "lblSlots";
            lblSlots.Size = new Size(64, 15);
            lblSlots.TabIndex = 11;
            lblSlots.Text = "Free Slots:";
            //
            // lstSlots
            //
            lstSlots.FormattingEnabled = true;
            lstSlots.ItemHeight = 15;
            lstSlots.Location = new Point(160, 315);
            lstSlots.Name = "lstSlots";
            lstSlots.Size = new Size(265, 154);
            lstSlots.TabIndex = 12;
            //
            // btnBook
            //
            btnBook.Image = Properties.Resources.Calendar_32;
            btnBook.ImageAlign = ContentAlignment.MiddleLeft;
            btnBook.Location = new Point(160, 480);
            btnBook.Name = "btnBook";
            btnBook.Size = new Size(130, 40);
            btnBook.TabIndex = 13;
            btnBook.Text = "Book";
            btnBook.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnBook.UseVisualStyleBackColor = true;
            //
            // btnClose
            //
            btnClose.Image = Properties.Resources.Close_32;
            btnClose.ImageAlign = ContentAlignment.MiddleLeft;
            btnClose.Location = new Point(295, 480);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(130, 40);
            btnClose.TabIndex = 14;
            btnClose.Text = "Close";
            btnClose.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnClose.UseVisualStyleBackColor = true;
            //
            // lblNoSlots
            //
            lblNoSlots.AutoSize = true;
            lblNoSlots.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNoSlots.ForeColor = Color.Firebrick;
            lblNoSlots.Location = new Point(160, 538);
            lblNoSlots.Name = "lblNoSlots";
            lblNoSlots.Size = new Size(121, 15);
            lblNoSlots.TabIndex = 15;
            lblNoSlots.Text = "No free slots today";
            lblNoSlots.Visible = false;
            //
            // btnJoinWaitingList
            //
            btnJoinWaitingList.Location = new Point(295, 530);
            btnJoinWaitingList.Name = "btnJoinWaitingList";
            btnJoinWaitingList.Size = new Size(130, 32);
            btnJoinWaitingList.TabIndex = 16;
            btnJoinWaitingList.Text = "Join Waiting List";
            btnJoinWaitingList.UseVisualStyleBackColor = true;
            btnJoinWaitingList.Visible = false;
            //
            // frmBookAppointment
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(600, 580);
            Controls.Add(btnJoinWaitingList);
            Controls.Add(lblNoSlots);
            Controls.Add(btnClose);
            Controls.Add(btnBook);
            Controls.Add(lstSlots);
            Controls.Add(lblSlots);
            Controls.Add(dtpDate);
            Controls.Add(lblDate);
            Controls.Add(cbDoctors);
            Controls.Add(lblDoctor);
            Controls.Add(lblPatientName);
            Controls.Add(btnNewPatient);
            Controls.Add(btnSearchPatient);
            Controls.Add(txtSocialID);
            Controls.Add(lblSocialID);
            Controls.Add(lblTitle);
            Controls.Add(pbBook);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmBookAppointment";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Book Appointment";
            ((System.ComponentModel.ISupportInitialize)pbBook).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pbBook;
        private Label lblTitle;
        private Label lblSocialID;
        private TextBox txtSocialID;
        private Button btnSearchPatient;
        private Button btnNewPatient;
        private Label lblPatientName;
        private Label lblDoctor;
        private ComboBox cbDoctors;
        private Label lblDate;
        private DateTimePicker dtpDate;
        private Label lblSlots;
        private ListBox lstSlots;
        private Button btnBook;
        private Button btnClose;
        private Label lblNoSlots;
        private Button btnJoinWaitingList;
    }
}
