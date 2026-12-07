using BL;
using System.Data;
using SlotList = DataStructures.LinkedList.LinkedList<BL.clsSlots>;

namespace UI
{
    public partial class frmReschedule : Form
    {
        private clsAppointment _appointment;
        private SlotList? _slots;   // the free slots shown in the list

        // the old time of the appointment, set after a successful reschedule (the caller offers it to the waiting list)
        public clsAppointment? OldSlot { get; private set; }

        public frmReschedule(clsAppointment appointment)
        {
            InitializeComponent();
            _appointment = appointment;

            Load += frmReschedule_Load;
            cbDoctors.SelectedIndexChanged += (s, e) => LoadSlots();
            dtpDate.ValueChanged += (s, e) => LoadSlots();
            btnSave.Click += btnSave_Click;
            btnClose.Click += btnClose_Click;
        }

        private void frmReschedule_Load(object? sender, EventArgs e)
        {
            dtpDate.MinDate = DateTime.Today;   // no rescheduling to the past

            var table = new DataTable();
            table.Columns.Add("ID", typeof(int));
            table.Columns.Add("Text");

            var doctors = Program.Doctors.GetAllDoctors();
            for (int i = 0; i < doctors.Length; i++)
                table.Rows.Add(doctors[i].DoctorID, doctors[i].Name + " - " + doctors[i].Specialty);

            cbDoctors.DisplayMember = "Text";
            cbDoctors.ValueMember = "ID";
            cbDoctors.DataSource = table;
            cbDoctors.SelectedValue = _appointment.DoctorID;   // start with the current doctor
        }

        private int SelectedDoctorID()
        {
            return cbDoctors.SelectedValue is int id ? id : -1;
        }

        private void LoadSlots()
        {
            lstSlots.Items.Clear();

            int doctorID = SelectedDoctorID();
            if (doctorID == -1) return;

            _slots = Program.Doctors.GetAvailableSlotsForDoctor(doctorID, dtpDate.Value.Date);
            for (int i = 0; i < _slots.Length; i++)
                lstSlots.Items.Add(_slots[i].StartTime.ToString(@"hh\:mm") + " - " + _slots[i].EndTime.ToString(@"hh\:mm"));
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            if (lstSlots.SelectedIndex == -1 || _slots == null)
            {
                MessageBox.Show("Select a slot first");
                return;
            }

            clsSlots slot = _slots[lstSlots.SelectedIndex];

            // keep a copy of the old time before changing it
            var oldSlot = new clsAppointment(_appointment.PatientID, _appointment.DoctorID, _appointment.AppointmentDate,
                _appointment.StartTime, _appointment.EndTime, _appointment.Status);

            clsValidationResult result = Program.Booking.RescheduleAppointment(_appointment.AppointmentID,
                SelectedDoctorID(), dtpDate.Value.Date, slot.StartTime, slot.EndTime);

            if (!result.IsValid)
            {
                MessageBox.Show(string.Join("\n", result.Errors), "Error");
                return;
            }

            OldSlot = oldSlot;
            MessageBox.Show("Appointment rescheduled");
            Close();
        }

        private void btnClose_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}
