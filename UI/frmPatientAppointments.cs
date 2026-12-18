using BL;

namespace UI
{
    public partial class frmPatientAppointments : Form
    {
        private clsPatient? _patient;   // the patient found by social ID

        public frmPatientAppointments()
        {
            InitializeComponent();

            btnSearch.Click += btnSearch_Click;
            tsmCancelAppointment.Click += tsmCancelAppointment_Click;
            tsmReschedule.Click += tsmReschedule_Click;
            tsmComplete.Click += tsmComplete_Click;
            dgvAppointments.CellMouseDown += dgvAppointments_CellMouseDown;
            btnClose.Click += btnClose_Click;
        }

        private void btnSearch_Click(object? sender, EventArgs e)
        {
            _patient = Program.Patients.GetBySocialID(txtSocialID.Text);
            lblPatientName.Text = _patient == null ? "Patient not found" : _patient.Name;
            LoadGrid();
        }

        private void LoadGrid()
        {
            dgvAppointments.Rows.Clear();
            lblRecordsCount.Text = "0";
            if (_patient == null) return;

            var appointments = _patient.GetAppointmentHistory();
            for (int i = 0; i < appointments.Length; i++)
            {
                clsAppointment a = appointments[i];
                string doctorName = Program.Doctors.GetDoctorByID(a.DoctorID)?.Name ?? "";

                dgvAppointments.Rows.Add(a.AppointmentID,
                    a.AppointmentDate.ToShortDateString(),
                    a.StartTime.ToString(@"hh\:mm") + " - " + a.EndTime.ToString(@"hh\:mm"),
                    doctorName,
                    a.Status.ToString());
            }
            lblRecordsCount.Text = appointments.Length.ToString();
        }

        private clsAppointment? SelectedAppointment()
        {
            if (_patient == null || dgvAppointments.CurrentRow?.Cells[0].Value is not int id)
                return null;

            var appointments = _patient.GetAppointmentHistory();
            for (int i = 0; i < appointments.Length; i++)
                if (appointments[i].AppointmentID == id)
                    return appointments[i];

            return null;
        }

        // right click selects the row under the mouse
        private void dgvAppointments_CellMouseDown(object? sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
                dgvAppointments.CurrentCell = dgvAppointments.Rows[e.RowIndex].Cells[1];
        }

        private void tsmCancelAppointment_Click(object? sender, EventArgs e)
        {
            clsAppointment? appointment = SelectedAppointment();
            if (appointment == null) return;

            if (MessageBox.Show("Cancel this appointment?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            clsValidationResult result = Program.Booking.CancelAppointment(appointment.AppointmentID);
            if (!result.IsValid)
            {
                MessageBox.Show(string.Join("\n", result.Errors), "Error");
                return;
            }

            OfferFreedSlot(appointment);
            LoadGrid();
        }

        private void tsmReschedule_Click(object? sender, EventArgs e)
        {
            clsAppointment? appointment = SelectedAppointment();
            if (appointment == null) return;

            var form = new frmReschedule(appointment);
            form.ShowDialog();

            if (form.OldSlot != null)
                OfferFreedSlot(form.OldSlot);
            LoadGrid();
        }

        private void tsmComplete_Click(object? sender, EventArgs e)
        {
            clsAppointment? appointment = SelectedAppointment();
            if (appointment == null) return;

            if (MessageBox.Show("Mark this appointment as completed?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            clsValidationResult result = Program.Booking.CompleteAppointment(appointment.AppointmentID);
            if (!result.IsValid)
            {
                MessageBox.Show(string.Join("\n", result.Errors), "Error");
                return;
            }

            LoadGrid();
        }

        // offers the freed slot to the waiting list, patient by patient
        private void OfferFreedSlot(clsAppointment freedSlot)
        {
            string time = freedSlot.StartTime.ToString(@"hh\:mm");

            clsValidationResult result = Program.WaitingList.offerfreedSlot(freedSlot, entry =>
            {
                string name = Program.Patients.GetByIDFromBST(entry.PatientID)?.Name ?? "A patient";
                string message = "A slot at " + time + " is now free.\n" + name + " is first in the waiting list.\nDoes the patient accept it?";
                return MessageBox.Show(message, "Waiting List", MessageBoxButtons.YesNo) == DialogResult.Yes;
            });

            if (!result.IsValid)
                MessageBox.Show(string.Join("\n", result.Errors), "Error");
        }

        private void btnClose_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}
