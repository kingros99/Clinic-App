namespace UI
{
    partial class frmReschedule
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
            pbReschedule = new PictureBox();
            lblTitle = new Label();
            lblDoctor = new Label();
            cbDoctors = new ComboBox();
            lblDate = new Label();
            dtpDate = new DateTimePicker();
            lblSlots = new Label();
            lstSlots = new ListBox();
            btnClose = new Button();
            btnSave = new Button();
            ((System.ComponentModel.ISupportInitialize)pbReschedule).BeginInit();
            SuspendLayout();
            //
            // pbReschedule
            //
            pbReschedule.Image = Properties.Resources.Appointments_512;
            pbReschedule.Location = new Point(180, 10);
            pbReschedule.Name = "pbReschedule";
            pbReschedule.Size = new Size(100, 100);
            pbReschedule.SizeMode = PictureBoxSizeMode.Zoom;
            pbReschedule.TabIndex = 0;
            pbReschedule.TabStop = false;
            //
            // lblTitle
            //
            lblTitle.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Red;
            lblTitle.Location = new Point(0, 112);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(460, 38);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Reschedule Appointment";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblDoctor
            //
            lblDoctor.AutoSize = true;
            lblDoctor.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDoctor.Location = new Point(20, 168);
            lblDoctor.Name = "lblDoctor";
            lblDoctor.Size = new Size(47, 15);
            lblDoctor.TabIndex = 2;
            lblDoctor.Text = "Doctor:";
            //
            // cbDoctors
            //
            cbDoctors.DropDownStyle = ComboBoxStyle.DropDownList;
            cbDoctors.FormattingEnabled = true;
            cbDoctors.Location = new Point(120, 165);
            cbDoctors.Name = "cbDoctors";
            cbDoctors.Size = new Size(300, 23);
            cbDoctors.TabIndex = 3;
            //
            // lblDate
            //
            lblDate.AutoSize = true;
            lblDate.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDate.Location = new Point(20, 208);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(64, 15);
            lblDate.TabIndex = 4;
            lblDate.Text = "New Date:";
            //
            // dtpDate
            //
            dtpDate.Format = DateTimePickerFormat.Short;
            dtpDate.Location = new Point(120, 205);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(160, 23);
            dtpDate.TabIndex = 5;
            //
            // lblSlots
            //
            lblSlots.AutoSize = true;
            lblSlots.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSlots.Location = new Point(20, 248);
            lblSlots.Name = "lblSlots";
            lblSlots.Size = new Size(64, 15);
            lblSlots.TabIndex = 6;
            lblSlots.Text = "Free Slots:";
            //
            // lstSlots
            //
            lstSlots.FormattingEnabled = true;
            lstSlots.ItemHeight = 15;
            lstSlots.Location = new Point(120, 245);
            lstSlots.Name = "lstSlots";
            lstSlots.Size = new Size(300, 139);
            lstSlots.TabIndex = 7;
            //
            // btnClose
            //
            btnClose.Image = Properties.Resources.Close_32;
            btnClose.ImageAlign = ContentAlignment.MiddleLeft;
            btnClose.Location = new Point(170, 400);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(120, 40);
            btnClose.TabIndex = 9;
            btnClose.Text = "Close";
            btnClose.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnClose.UseVisualStyleBackColor = true;
            //
            // btnSave
            //
            btnSave.Image = Properties.Resources.Save_32;
            btnSave.ImageAlign = ContentAlignment.MiddleLeft;
            btnSave.Location = new Point(300, 400);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(120, 40);
            btnSave.TabIndex = 8;
            btnSave.Text = "Save";
            btnSave.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSave.UseVisualStyleBackColor = true;
            //
            // frmReschedule
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(460, 460);
            Controls.Add(btnSave);
            Controls.Add(btnClose);
            Controls.Add(lstSlots);
            Controls.Add(lblSlots);
            Controls.Add(dtpDate);
            Controls.Add(lblDate);
            Controls.Add(cbDoctors);
            Controls.Add(lblDoctor);
            Controls.Add(lblTitle);
            Controls.Add(pbReschedule);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmReschedule";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Reschedule Appointment";
            ((System.ComponentModel.ISupportInitialize)pbReschedule).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pbReschedule;
        private Label lblTitle;
        private Label lblDoctor;
        private ComboBox cbDoctors;
        private Label lblDate;
        private DateTimePicker dtpDate;
        private Label lblSlots;
        private ListBox lstSlots;
        private Button btnClose;
        private Button btnSave;
    }
}
