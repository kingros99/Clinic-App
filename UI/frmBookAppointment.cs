using BL;
using System.Data;
using SlotList = DataStructures.LinkedList.LinkedList<BL.clsSlots>;

namespace UI
{
    public partial class frmBookAppointment : Form
    {
        private clsPatient? _patient;   // the patient found by social ID
        private SlotList? _slots;       // the free slots shown in the list

        public frmBookAppointment()
        {
            InitializeComponent();

            Load += frmBookAppointment_Load;
            btnSearchPatient.Click += btnSearchPatient_Click;
            btnNewPatient.Click += btnNewPatient_Click;
            cbDoctors.SelectedIndexChanged += (s, e) => LoadSlots();
            dtpDate.ValueChanged += (s, e) => LoadSlots();
            btnBook.Click += btnBook_Click;
            btnJoinWaitingList.Click += btnJoinWaitingList_Click;
            btnClose.Click += btnClose_Click;
        }

        private void frmBookAppointment_Load(object? sender, EventArgs e)
        {
            dtpDate.MinDate = DateTime.Today;   // no booking in the past

            var table = new DataTable();
            table.Columns.Add("ID", typeof(int));
            table.Columns.Add("Text");

            var doctors = Program.Doctors.GetAllDoctors();
            for (int i = 0; i < doctors.Length; i++)
                table.Rows.Add(doctors[i].DoctorID, doctors[i].Name + " - " + doctors[i].Specialty);

            cbDoctors.DisplayMember = "Text";
            cbDoctors.ValueMember = "ID";
            cbDoctors.DataSource = table;
        }

        private int SelectedDoctorID()
        {
            return cbDoctors.SelectedValue is int id ? id : -1;
        }

        // shows the free slots of the selected doctor on the selected date
        private void LoadSlots()
        {
            lstSlots.Items.Clear();
            lblNoSlots.Visible = false;
            btnJoinWaitingList.Visible = false;

            int doctorID = SelectedDoctorID();
            if (doctorID == -1) return;

            _slots = Program.Doctors.GetAvailableSlotsForDoctor(doctorID, dtpDate.Value.Date);
            for (int i = 0; i < _slots.Length; i++)
                lstSlots.Items.Add(_slots[i].StartTime.ToString(@"hh\:mm") + " - " + _slots[i].EndTime.ToString(@"hh\:mm"));

            if (_slots.Length > 0) return;

            lblNoSlots.Text = "No free slots";
            lblNoSlots.Visible = true;

            // join the waiting list only if today still has slots but they are all booked
            clsDoctor? doctor = Program.Doctors.GetDoctorByID(doctorID);
            btnJoinWaitingList.Visible = dtpDate.Value.Date == DateTime.Today
                                         && doctor != null
                                         && doctor.GenerateSlots(DateTime.Today).Length > 0;
        }

        private void btnSearchPatient_Click(object? sender, EventArgs e)
        {
            _patient = Program.Patients.GetBySocialID(txtSocialID.Text);
            lblPatientName.Text = _patient == null ? "Patient not found" : _patient.Name;
        }

        private void btnNewPatient_Click(object? sender, EventArgs e)
        {
            new frmAddUpdatePatient().ShowDialog();   // after saving, search for the patient by social ID
        }

        private void btnBook_Click(object? sender, EventArgs e)
        {
            if (_patient == null)
            {
                MessageBox.Show("Search for a patient first");
                return;
            }
            if (lstSlots.SelectedIndex == -1 || _slots == null)
            {
                MessageBox.Show("Select a slot first");
                return;
            }

            clsSlots slot = _slots[lstSlots.SelectedIndex];
            BookingResult result = Program.Booking.BookAppointment(_patient.PatientID, SelectedDoctorID(),
                dtpDate.Value.Date, slot.StartTime, slot.EndTime);

            if (result.IsSuccess)
            {
                MessageBox.Show("Appointment booked");
                LoadSlots();
            }
            else
                MessageBox.Show(string.Join("\n", result.ValidationResult.Errors), "Error");
        }

        private void btnJoinWaitingList_Click(object? sender, EventArgs e)
        {
            if (_patient == null)
            {
                MessageBox.Show("Search for a patient first");
                return;
            }

            clsValidationResult result = Program.WaitingList.addToWaitingList(_patient.PatientID, SelectedDoctorID());
            if (result.IsValid)
                MessageBox.Show("Added to the waiting list");
            else
                MessageBox.Show(string.Join("\n", result.Errors), "Error");
        }

        private void btnClose_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}
