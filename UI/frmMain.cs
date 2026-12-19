namespace UI
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        private void tsmPatients_Click(object sender, EventArgs e)
        {
            new frmManagePatients().ShowDialog();
        }

        private void tsmDoctors_Click(object sender, EventArgs e)
        {
            new frmManageDoctors().ShowDialog();
        }



        private void tsmPatientAppointments_Click(object sender, EventArgs e)
        {
            new frmPatientAppointments().ShowDialog();
        }

        private void tsmBookAppointment_Click(object sender, EventArgs e)
        {
            new frmBookAppointment().ShowDialog();
        }

        private void tsmReports_Click(object sender, EventArgs e)
        {
            new frmReports().ShowDialog();
        }
    }
}
