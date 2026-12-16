
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using PayrollSystem.Data;

namespace PayrollSystem.Forms
{
    public partial class WorkRecordEditForm : Form
    {
        public int EmployeeID { get; private set; }
        public int WorkTypeID { get; private set; }
        public DateTime WorkDate { get; private set; }
        public string WorkDescription { get; private set; }
        public string Comment { get; private set; }
        public decimal Quantity { get; private set; }
        public decimal UnitPrice { get; private set; }

        public WorkRecordEditForm(int id = 0)
        {
            InitializeComponent();

            btnSave.Click += btnSave_Click;

            btnCancel.Click += (s, e) =>
            {
                DialogResult = DialogResult.Cancel;
                Close();
            };

            // Описание вида работы нельзя редактировать здесь.
            txtDescription.ReadOnly = true;
            txtDescription.Multiline = true;

            // При выборе вида работы показываем его описание.
            cmbWorkType.SelectedIndexChanged +=
                cmbWorkType_SelectedIndexChanged;

            LoadEmployees();
            LoadWorkTypes();

            txtQuantity.Text = "1";
            txtPrice.Text = "0";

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
              ORDER BY LastName", con);

                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbEmployee.DataSource = dt;
                cmbEmployee.DisplayMember = "FullName";
                cmbEmployee.ValueMember = "EmployeeID";
            }
        }

        private void LoadWorkTypes()
        {
            using (SqlConnection con = DB.GetConnection())
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    @"SELECT WorkTypeID, WorkTypeName, Description
                      FROM WorkTypes
                      ORDER BY WorkTypeName", con);

                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbWorkType.DataSource = dt;
                cmbWorkType.DisplayMember = "WorkTypeName";
                cmbWorkType.ValueMember = "WorkTypeID";
                cmbWorkType.SelectedIndex = -1;

                txtDescription.Clear();
            }
        }

        private void cmbWorkType_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            DataRowView row = cmbWorkType.SelectedItem as DataRowView;

            if (row != null)
            {
                txtDescription.Text =
                    row["Description"] == DBNull.Value
                        ? ""
                        : Convert.ToString(row["Description"]);
            }
            else
            {
                txtDescription.Clear();
            }
        }

        private void LoadRecord(int id)
        {
            using (SqlConnection con = DB.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    @"SELECT EmployeeID, WorkDate, WorkDescription,
                             WorkTypeID, Comment, Quantity, UnitPrice
                      FROM WorkRecords
                      WHERE WorkRecordID = @id", con);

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

                        if (r["WorkTypeID"] != DBNull.Value)
                        {
                            cmbWorkType.SelectedValue =
                                Convert.ToInt32(r["WorkTypeID"]);
                        }

                        txtComment.Text =
                            r["Comment"] == DBNull.Value
                                ? ""
                                : r["Comment"].ToString();

                        txtQuantity.Text = r["Quantity"].ToString();
                        txtPrice.Text = r["UnitPrice"].ToString();
                    }
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            decimal quantity;
            decimal price;

            if (cmbEmployee.SelectedValue == null)
            {
                MessageBox.Show("Выберите сотрудника.");
                return;
            }

            if (cmbWorkType.SelectedValue == null)
            {
                MessageBox.Show("Выберите вид работы.");
                return;
            }

            if (!decimal.TryParse(txtQuantity.Text, out quantity) ||
                !decimal.TryParse(txtPrice.Text, out price) ||
                quantity <= 0 || price < 0)
            {
                MessageBox.Show("Проверьте количество и цену.");
                return;
            }

            EmployeeID = Convert.ToInt32(cmbEmployee.SelectedValue);
            WorkTypeID = Convert.ToInt32(cmbWorkType.SelectedValue);
            WorkDate = dtpWorkDate.Value.Date;

            // Сохраняем название выбранного вида работы.
            WorkDescription = cmbWorkType.Text.Trim();

            // Сохраняем отдельный комментарий к записи.
            Comment = txtComment.Text.Trim();

            Quantity = quantity;
            UnitPrice = price;

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
