using BL;

namespace UI
{
    public partial class frmAddUpdatePatient : Form
    {
        private int _patientID;   

        public frmAddUpdatePatient(int patientID = -1)
        {
            InitializeComponent();
            btnSave.Click += btnSave_Click;
            btnClose.Click += btnClose_Click;
            _patientID = patientID;
        }

        private void frmAddUpdatePatient_Load(object? sender, EventArgs e)
        {
            if (_patientID == -1)
                return;   // mode new 

            // mode update 
            clsPatient? patient = Program.Patients.GetByIDFromBST(_patientID);
            if (patient == null)
            {
                MessageBox.Show("Patient not found");
                Close();
                return;
            }
            // fill patient data 
            lblTitle.Text = "Update Patient";
            lblPatientID.Text = patient.PatientID.ToString();
            txtName.Text = patient.Name;
            txtEmail.Text = patient.Email;
            txtPhone.Text = patient.PhoneNumber;
            txtSocialID.Text = patient.SocialID;
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            clsValidationResult result;

            if (_patientID == -1)
            {
                result = Program.Patients.Register(txtName.Text, txtEmail.Text, txtPhone.Text, txtSocialID.Text, out int newID);
                if (result.IsValid)
                {
                    _patientID = newID;                 // from now on this form is in update mode
                    lblPatientID.Text = newID.ToString();
                    lblTitle.Text = "Update Patient";
                }
            }
            else
            {
                result = Program.Patients.Update(_patientID, txtName.Text, txtEmail.Text, txtPhone.Text, txtSocialID.Text);
            }

            if (result.IsValid)
                MessageBox.Show("Saved successfully");
            else
                MessageBox.Show(string.Join("\n", result.Errors), "Error");
        }

        private void btnClose_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}