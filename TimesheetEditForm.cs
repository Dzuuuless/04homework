
using PayrollSystem.Data;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Xml.Linq;

namespace PayrollSystem.Forms
{
    public partial class TimesheetEditForm : Form
    {
        public int EmployeeID { get; private set; }
        public DateTime WorkDate { get; private set; }
        public decimal HoursWorked { get; private set; }
        public decimal OvertimeHours { get; private set; }
        public string Comment { get; private set; }

        public TimesheetEditForm(int id = 0)
        {
            InitializeComponent();

            btnSave.Click += btnSave_Click;
            btnCancel.Click += (s, e) =>
            {
                DialogResult = DialogResult.Cancel;
                Close();
            };

            LoadEmployees();

            txtHours.Text = "8";
            txtOvertime.Text = "0";

            if (id > 0)
                LoadRecord(id);
        }

        private void LoadEmployees()
        {
            using (SqlConnection con = DB.GetConnection())
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    @"SELECT EmployeeID,
                      LastName + ' ' + FirstName AS FullName
                      FROM Employees
                      WHERE IsActive = 1
                      ORDER BY LastName", con);

                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbEmployee.DataSource = dt;
                cmbEmployee.DisplayMember = "FullName";
                cmbEmployee.ValueMember = "EmployeeID";
            }
        }

        private void LoadRecord(int id)
        {
            using (SqlConnection con = DB.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT * FROM Timesheets WHERE TimesheetID = @id", con);

                cmd.Parameters.AddWithValue("@id", id);
                con.Open();

                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    if (r.Read())
                    {
                        cmbEmployee.SelectedValue =
                            Convert.ToInt32(r["EmployeeID"]);

                        dtpWorkDate.Value =
                            Convert.ToDateTime(r["WorkDate"]);

                        txtHours.Text = r["HoursWorked"].ToString();
                        txtOvertime.Text = r["OvertimeHours"].ToString();

                        txtComment.Text = r["Comment"] == DBNull.Value
                            ? "" : r["Comment"].ToString();
                    }
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            decimal hours;
            decimal overtime;

            if (cmbEmployee.SelectedValue == null)
            {
                MessageBox.Show("Выберите сотрудника.");
                return;
            }

            if (!decimal.TryParse(txtHours.Text, out hours) ||
                !decimal.TryParse(txtOvertime.Text, out overtime))
            {
                MessageBox.Show("Введите корректное количество часов.");
                return;
            }

            if (hours < 0 || overtime < 0)
            {
                MessageBox.Show("Количество часов не может быть отрицательным.");
                return;
            }

            if (hours > 24)
            {
                MessageBox.Show("Обычное рабочее время не может превышать 24 часа в сутки.");
                return;
            }

            if (overtime > 4)
            {
                MessageBox.Show("Сверхурочные не могут превышать 4 часа в сутки.");
                return;
            }

            if (overtime > 0 && hours + overtime < 8)
            {
                MessageBox.Show(
                    "Нельзя указать сверхурочные, если общее рабочее время за день меньше 8 часов.");
                return;
            }

            if (hours + overtime > 24)
            {
                MessageBox.Show("Общее рабочее время не может превышать 24 часа в сутки.");
                return;
            }

            EmployeeID = Convert.ToInt32(cmbEmployee.SelectedValue);
            WorkDate = dtpWorkDate.Value.Date;
            HoursWorked = hours;
            OvertimeHours = overtime;
            Comment = txtComment.Text.Trim();

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
