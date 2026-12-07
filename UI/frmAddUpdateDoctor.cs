using BL;

namespace UI
{
    public partial class frmAddUpdateDoctor : Form
    {
        private int _doctorID;   // -1 means add new doctor

        public frmAddUpdateDoctor(int doctorID = -1)
        {
            InitializeComponent();
            Load += frmAddUpdateDoctor_Load;
            btnSave.Click += btnSave_Click;
            btnClose.Click += btnClose_Click;
            _doctorID = doctorID;
        }

        private void frmAddUpdateDoctor_Load(object? sender, EventArgs e)
        {
            cbSpecialty.DataSource = DoctorsService.GetSpecialties();

            if (_doctorID == -1)
            {
                dtpStartTime.Value = DateTime.Today.AddHours(9);
                dtpEndTime.Value = DateTime.Today.AddHours(17);
                return;
            }

            clsDoctor? doctor = Program.Doctors.GetDoctorByID(_doctorID);
            if (doctor == null)
            {
                MessageBox.Show("Doctor not found");
                Close();
                return;
            }

            lblTitle.Text = "Update Doctor";
            lblDoctorID.Text = doctor.DoctorID.ToString();
            txtName.Text = doctor.Name;
            txtEmail.Text = doctor.Email;
            txtPhone.Text = doctor.PhoneNumber;
            txtSocialID.Text = doctor.SocialID;
            cbSpecialty.SelectedItem = doctor.Specialty;
            dtpStartTime.Value = DateTime.Today + doctor.startTime;
            dtpEndTime.Value = DateTime.Today + doctor.endTime;
            numSessionTime.Value = doctor.sessionTime;

            // the BL can't update these three
            dtpStartTime.Enabled = false;
            dtpEndTime.Enabled = false;
            numSessionTime.Enabled = false;
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            var specialty = (enDoctorSpecialty)cbSpecialty.SelectedItem!;
            clsValidationResult result;

            if (_doctorID == -1)
                result = Program.Doctors.RegisterDoctor(txtName.Text, txtEmail.Text, txtPhone.Text, txtSocialID.Text,
                    specialty, dtpStartTime.Value.TimeOfDay, dtpEndTime.Value.TimeOfDay, (int)numSessionTime.Value);
            else
                result = Program.Doctors.UpdateDoctor(_doctorID, txtName.Text, txtEmail.Text, txtPhone.Text, txtSocialID.Text, specialty);

            if (!result.IsValid)
            {
                MessageBox.Show(string.Join("\n", result.Errors), "Error");
                return;
            }

            MessageBox.Show("Saved successfully");
            if (_doctorID == -1)
                Close();   // the BL doesn't return the new ID, so we close after adding
        }

        private void btnClose_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}
