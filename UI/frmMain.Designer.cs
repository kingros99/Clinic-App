namespace UI
{
    partial class frmMain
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
            msMain = new MenuStrip();
            tsmAppointments = new ToolStripMenuItem();
            tsmBookAppointment = new ToolStripMenuItem();
            tsmPatientAppointments = new ToolStripMenuItem();
            tsmReports = new ToolStripMenuItem();
            tsmPatients = new ToolStripMenuItem();
            tsmDoctors = new ToolStripMenuItem();
            pbLogo = new PictureBox();
            lblTitle = new Label();
            msMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbLogo).BeginInit();
            SuspendLayout();
            // 
            // msMain
            // 
            msMain.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            msMain.ImageScalingSize = new Size(32, 32);
            msMain.Items.AddRange(new ToolStripItem[] { tsmAppointments, tsmPatients, tsmDoctors });
            msMain.Location = new Point(0, 0);
            msMain.Name = "msMain";
            msMain.Padding = new Padding(7, 3, 0, 3);
            msMain.Size = new Size(1029, 42);
            msMain.TabIndex = 0;
            msMain.Text = "menuStrip1";
            // 
            // tsmAppointments
            // 
            tsmAppointments.DropDownItems.AddRange(new ToolStripItem[] { tsmBookAppointment, tsmPatientAppointments, tsmReports });
            tsmAppointments.Image = Properties.Resources.Calendar_32;
            tsmAppointments.Name = "tsmAppointments";
            tsmAppointments.Size = new Size(171, 36);
            tsmAppointments.Text = "Appointments";
            // 
            // tsmBookAppointment
            // 
            tsmBookAppointment.Image = Properties.Resources.Book_32;
            tsmBookAppointment.Name = "tsmBookAppointment";
            tsmBookAppointment.Size = new Size(283, 38);
            tsmBookAppointment.Text = "Book Appointment";
            tsmBookAppointment.Click += tsmBookAppointment_Click;
            // 
            // tsmPatientAppointments
            // 
            tsmPatientAppointments.Image = Properties.Resources.PersonDetails_32;
            tsmPatientAppointments.Name = "tsmPatientAppointments";
            tsmPatientAppointments.Size = new Size(283, 38);
            tsmPatientAppointments.Text = "Patient Appointments";
            tsmPatientAppointments.Click += tsmPatientAppointments_Click;
            // 
            // tsmReports
            // 
            tsmReports.Image = Properties.Resources.Number_32;
            tsmReports.Name = "tsmReports";
            tsmReports.Size = new Size(283, 38);
            tsmReports.Text = "Reports";
            tsmReports.Click += tsmReports_Click;
            // 
            // tsmPatients
            // 
            tsmPatients.Image = Properties.Resources.People_64;
            tsmPatients.Name = "tsmPatients";
            tsmPatients.Size = new Size(120, 36);
            tsmPatients.Text = "Patients";
            tsmPatients.Click += tsmPatients_Click;
            // 
            // tsmDoctors
            // 
            tsmDoctors.Image = Properties.Resources.Users_64;
            tsmDoctors.Name = "tsmDoctors";
            tsmDoctors.Size = new Size(118, 36);
            tsmDoctors.Text = "Doctors";
            tsmDoctors.Click += tsmDoctors_Click;
            // 
            // pbLogo
            // 
            pbLogo.Image = Properties.Resources.Appointments_512;
            pbLogo.Location = new Point(366, 147);
            pbLogo.Margin = new Padding(3, 4, 3, 4);
            pbLogo.Name = "pbLogo";
            pbLogo.Size = new Size(297, 347);
            pbLogo.SizeMode = PictureBoxSizeMode.Zoom;
            pbLogo.TabIndex = 1;
            pbLogo.TabStop = false;
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.SteelBlue;
            lblTitle.Location = new Point(0, 520);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(1029, 67);
            lblTitle.TabIndex = 2;
            lblTitle.Text = "Clinic Appointments";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1029, 693);
            Controls.Add(lblTitle);
            Controls.Add(pbLogo);
            Controls.Add(msMain);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MainMenuStrip = msMain;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "frmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Clinic";
            msMain.ResumeLayout(false);
            msMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbLogo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip msMain;
        private ToolStripMenuItem tsmAppointments;
        private ToolStripMenuItem tsmBookAppointment;
        private ToolStripMenuItem tsmPatientAppointments;
        private ToolStripMenuItem tsmReports;
        private ToolStripMenuItem tsmPatients;
        private ToolStripMenuItem tsmDoctors;
        private PictureBox pbLogo;
        private Label lblTitle;
    }
}
