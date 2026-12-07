using BL;
using System.Data;
using DoctorList = DataStructures.LinkedList.LinkedList<BL.clsDoctor>;

namespace UI
{
    public partial class frmManageDoctors : Form
    {
        public frmManageDoctors()
        {
            InitializeComponent();

            Load += frmManageDoctors_Load;
            btnAddNewDoctor.Click += btnAddNewDoctor_Click;
            btnClose.Click += btnClose_Click;
            tsmEdit.Click += tsmEdit_Click;
            tsmDelete.Click += tsmDelete_Click;
            dgvDoctors.CellMouseDown += dgvDoctors_CellMouseDown;
            txtFilterValue.TextChanged += (s, e) => RefreshGrid();
            cbFilterBy.SelectedIndexChanged += cbFilterBy_SelectedIndexChanged;
            tsmWaitingList.Click += tsmWaitingList_Click;
        }

        private void frmManageDoctors_Load(object? sender, EventArgs e)
        {
            cbFilterBy.SelectedIndex = 0;
            RefreshGrid();
        }

        // returns the doctors that match the filter (all doctors if no filter)
        private DoctorList GetFilteredDoctors()
        {
            string value = txtFilterValue.Text.Trim();

            if (cbFilterBy.Text == "None" || value == "")
                return Program.Doctors.GetAllDoctors();

            DoctorList result = new DoctorList();

            if (cbFilterBy.Text == "Doctor ID")
            {
                if (int.TryParse(value, out int id))
                {
                    clsDoctor? d = Program.Doctors.GetDoctorByID(id);
                    if (d != null)
                        result.InsertAtEnd(d);
                }
            }
            else if (cbFilterBy.Text == "Name")
            {
                result = Program.Doctors.SearchByName(value);
            }
            else if (cbFilterBy.Text == "Specialty")
            {
                if (Enum.TryParse(value, true, out enDoctorSpecialty specialty))
                    result = Program.Doctors.GetBySpecialty(specialty);
            }
            else if (cbFilterBy.Text == "Social ID")
            {
                clsDoctor? found = clsDoctor.GetDoctorBySocialID(value);
                if (found != null)
                {
                    clsDoctor? d = Program.Doctors.GetDoctorByID(found.DoctorID);
                    if (d != null)
                        result.InsertAtEnd(d);
                }
            }

            return result;
        }

        private void cbFilterBy_SelectedIndexChanged(object? sender, EventArgs e)
        {
            txtFilterValue.Clear();
            txtFilterValue.Visible = cbFilterBy.Text != "None";
            RefreshGrid();
        }

        // fills the grid with the doctors
        private void RefreshGrid()
        {
            DoctorList doctors = GetFilteredDoctors();

            var table = new DataTable();
            table.Columns.Add("ID", typeof(int));
            table.Columns.Add("Name");
            table.Columns.Add("Email");
            table.Columns.Add("Phone");
            table.Columns.Add("Social ID");
            table.Columns.Add("Specialty");
            table.Columns.Add("Working Hours");
            table.Columns.Add("Session (min)");

            for (int i = 0; i < doctors.Length; i++)
            {
                clsDoctor d = doctors[i];
                table.Rows.Add(d.DoctorID, d.Name, d.Email, d.PhoneNumber, d.SocialID, d.Specialty.ToString(),
                    d.startTime.ToString(@"hh\:mm") + " - " + d.endTime.ToString(@"hh\:mm"), d.sessionTime);
            }

            dgvDoctors.DataSource = table;
            lblRecordsCount.Text = doctors.Length.ToString();
        }

        private int SelectedDoctorID()
        {
            return dgvDoctors.CurrentRow == null ? -1 : (int)dgvDoctors.CurrentRow.Cells[0].Value;
        }

        // right click selects the row under the mouse, so Edit and Delete work on the right doctor
        private void dgvDoctors_CellMouseDown(object? sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
                dgvDoctors.CurrentCell = dgvDoctors.Rows[e.RowIndex].Cells[0];
        }

        private void btnAddNewDoctor_Click(object? sender, EventArgs e)
        {
            new frmAddUpdateDoctor().ShowDialog();
            RefreshGrid();
        }

        private void tsmEdit_Click(object? sender, EventArgs e)
        {
            int id = SelectedDoctorID();
            if (id == -1) return;

            new frmAddUpdateDoctor(id).ShowDialog();
            RefreshGrid();
        }

        private void tsmDelete_Click(object? sender, EventArgs e)
        {
            int id = SelectedDoctorID();
            if (id == -1) return;

            if (MessageBox.Show("Delete this doctor?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            clsValidationResult result = Program.Doctors.DeleteDoctor(id);
            if (result.IsValid)
                RefreshGrid();
            else
                MessageBox.Show(string.Join("\n", result.Errors), "Error");
        }

        private void tsmWaitingList_Click(object? sender, EventArgs e)
        {
            int id = SelectedDoctorID();
            if (id == -1) return;

            new frmWaitingList(id).ShowDialog();
        }

        private void btnClose_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}
