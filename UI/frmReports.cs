using BL;
using System.Data;
using AppointmentList = DataStructures.LinkedList.LinkedList<BL.clsAppointment>;

namespace UI
{
    public partial class frmReports : Form
    {
        public frmReports()
        {
            InitializeComponent();

            Load += frmReports_Load;
            cbFilterBy.SelectedIndexChanged += cbFilterBy_SelectedIndexChanged;
            dtpDate.ValueChanged += (s, e) => RefreshGrid();
            cbDoctors.SelectedIndexChanged += (s, e) => RefreshGrid();
            cbStatus.SelectedIndexChanged += (s, e) => RefreshGrid();
            btnClose.Click += (s, e) => Close();
        }

        private void frmReports_Load(object? sender, EventArgs e)
        {
            var table = new DataTable();
            table.Columns.Add("ID", typeof(int));
            table.Columns.Add("Name");

            var doctors = Program.Doctors.GetAllDoctors();
            for (int i = 0; i < doctors.Length; i++)
                table.Rows.Add(doctors[i].DoctorID, doctors[i].Name);

            cbDoctors.DisplayMember = "Name";
            cbDoctors.ValueMember = "ID";
            cbDoctors.DataSource = table;

            cbStatus.SelectedIndex = 0;
            cbFilterBy.SelectedIndex = 0;
        }

        private void cbFilterBy_SelectedIndexChanged(object? sender, EventArgs e)
        {
            enReportFilter filter = (enReportFilter)cbFilterBy.SelectedIndex;

            dtpDate.Visible = filter == enReportFilter.Date;
            cbDoctors.Visible = filter == enReportFilter.Doctor;
            cbStatus.Visible = filter == enReportFilter.Status;
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            if (cbFilterBy.SelectedIndex == -1) return;

            enReportFilter filter = (enReportFilter)cbFilterBy.SelectedIndex;
            AppointmentList list;

            if (filter == enReportFilter.Date)
            {
                list = Program.Reports.GetAppointmentsByDate(dtpDate.Value);
            }
            else if (filter == enReportFilter.Doctor)
            {
                list = Program.Reports.GetAppointmentsByDoctor(Convert.ToInt32(cbDoctors.SelectedValue));
            }
            else if (filter == enReportFilter.Status)
            {
                enAppointmentStatus status = enAppointmentStatus.Confirmed;
                if (cbStatus.Text == "Completed")
                    status = enAppointmentStatus.Completed;
                else if (cbStatus.Text == "Cancelled")
                    status = enAppointmentStatus.Cancelled;

                list = Program.Reports.GetAppointmentsByStatus(status);
            }
            else
            {
                list = Program.Reports.GetAllAppointments();
            }

            Program.Reports.sort(list);

            dgvReport.Rows.Clear();
            for (int i = 0; i < list.Length; i++)
            {
                clsAppointment a = list[i];
                dgvReport.Rows.Add(
                    a.AppointmentDate.ToShortDateString(),
                    a.StartTime.ToString(@"hh\:mm") + " - " + a.EndTime.ToString(@"hh\:mm"),
                    Program.Patients.GetByIDFromBST(a.PatientID)?.Name ?? "",
                    Program.Doctors.GetDoctorByID(a.DoctorID)?.Name ?? "",
                    a.Status.ToString());
            }

            Program.Reports.CountStatuses(list, out int completed, out int cancelled, out int upcoming);
            lblTotalCount.Text = list.Length.ToString();
            lblCompletedCount.Text = completed.ToString();
            lblCancelledCount.Text = cancelled.ToString();
            lblUpcomingCount.Text = upcoming.ToString();
        }
    }
}
