using BL;

namespace UI
{
    public partial class frmWaitingList : Form
    {
        private int _doctorID;

        public frmWaitingList(int doctorID)
        {
            InitializeComponent();
            _doctorID = doctorID;

            Load += frmWaitingList_Load;
            btnClose.Click += btnClose_Click;
        }

        private void frmWaitingList_Load(object? sender, EventArgs e)
        {
            lblDoctorName.Text = Program.Doctors.GetDoctorByID(_doctorID)?.Name ?? "";

            var entries = Program.WaitingList.GetWaitingListForDoctor(_doctorID);
            for (int i = 0; i < entries.Length; i++)
            {
                clsPatient? patient = Program.Patients.GetByIDFromBST(entries[i].PatientID);
                dgvWaitingList.Rows.Add(i + 1, patient?.Name, patient?.SocialID, entries[i].CreatedAt.ToString("HH:mm"));
            }
            lblRecordsCount.Text = entries.Length.ToString();
        }

        private void btnClose_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}
