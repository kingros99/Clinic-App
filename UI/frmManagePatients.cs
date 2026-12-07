using BL;
using System.Data;
using PatientList = DataStructures.LinkedList.LinkedList<BL.clsPatient>;

namespace UI
{
    public partial class frmManagePatients : Form
    {
        public frmManagePatients()
        {
            InitializeComponent();

            Load += frmManagePatients_Load;
            btnAddNewPatient.Click += btnAddNewPatient_Click;
            btnClose.Click += btnClose_Click;
            tsmEdit.Click += tsmEdit_Click;
            tsmDelete.Click += tsmDelete_Click;
            dgvPatients.CellMouseDown += dgvPatients_CellMouseDown;
            txtFilterValue.TextChanged += (s, e) => RefreshGrid();
            cbFilterBy.SelectedIndexChanged += cbFilterBy_SelectedIndexChanged;
        }

        private void frmManagePatients_Load(object? sender, EventArgs e)
        {
            cbFilterBy.SelectedIndex = 0;   
            RefreshGrid();
        }

        // returns the patients that match the filter (all patients if no filter)
        private PatientList GetFilteredPatients()
        {
            string value = txtFilterValue.Text.Trim();

            if (cbFilterBy.Text == "None" || value == "")
                return Program.Patients.GetAll();

            PatientList result = new PatientList();

            if (cbFilterBy.Text == "Patient ID")
            {
                if (int.TryParse(value, out int id))
                {
                    clsPatient? p = Program.Patients.GetByIDFromBST(id);
                    if (p != null)
                        result.InsertAtEnd(p);
                }
            }
            else if (cbFilterBy.Text == "Name")
            {
                result = Program.Patients.SearchByName(value);
            }
            else if (cbFilterBy.Text == "Social ID")
            {
                clsPatient? p = Program.Patients.GetBySocialID(value);
                if (p != null)
                    result.InsertAtEnd(p);
            }

            return result;
        }

        private void cbFilterBy_SelectedIndexChanged(object? sender, EventArgs e)
        {
            txtFilterValue.Clear();                           // this refreshes the grid too (TextChanged)
            txtFilterValue.Visible = cbFilterBy.Text != "None";
            RefreshGrid();
        }

        // fills the grid with the patients
        private void RefreshGrid()
        {
            PatientList patients = GetFilteredPatients();

            var table = new DataTable();
            table.Columns.Add("ID", typeof(int));
            table.Columns.Add("Name");
            table.Columns.Add("Email");
            table.Columns.Add("Phone");
            table.Columns.Add("Social ID");

            for (int i = 0; i < patients.Length; i++)
            {
                clsPatient p = patients[i];
                table.Rows.Add(p.PatientID, p.Name, p.Email, p.PhoneNumber, p.SocialID);
            }

            dgvPatients.DataSource = table;
            lblRecordsCount.Text = patients.Length.ToString();
        }

       
        private int SelectedPatientID()
        {
            return dgvPatients.CurrentRow == null ? -1 : (int)dgvPatients.CurrentRow.Cells[0].Value;
        }

        // right click selects the row under the mouse, so Edit and Delete work on the right patient
        private void dgvPatients_CellMouseDown(object? sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
                dgvPatients.CurrentCell = dgvPatients.Rows[e.RowIndex].Cells[0];
        }

        private void btnAddNewPatient_Click(object? sender, EventArgs e)
        {
            new frmAddUpdatePatient().ShowDialog();
            RefreshGrid();   // refresh after the form closes
        }

        private void tsmEdit_Click(object? sender, EventArgs e)
        {
            int id = SelectedPatientID();
            if (id == -1) return;

            new frmAddUpdatePatient(id).ShowDialog();
            RefreshGrid();
        }

        private void tsmDelete_Click(object? sender, EventArgs e)
        {
            int id = SelectedPatientID();
            if (id == -1) return;

            if (MessageBox.Show("Delete this patient?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            clsValidationResult result = Program.Patients.DeleteFromTree(id);
            if (result.IsValid)
                RefreshGrid();
            else
                MessageBox.Show(string.Join("\n", result.Errors), "Error");
        }

        private void btnClose_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}
