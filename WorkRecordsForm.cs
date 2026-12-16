
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using PayrollSystem.Data;

namespace PayrollSystem.Forms
{
    public partial class WorkRecordsForm : Form
    {
        public WorkRecordsForm()
        {
            InitializeComponent();

            btnAdd.Click += btnAdd_Click;
            btnEdit.Click += btnEdit_Click;
            btnDelete.Click += btnDelete_Click;
            btnRefresh.Click += (s, e) => LoadRecords();
            btnClose.Click += (s, e) => Close();

            dgvWorkRecords.ReadOnly = true;
            dgvWorkRecords.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvWorkRecords.MultiSelect = false;
            dgvWorkRecords.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            LoadRecords();
        }

        private void LoadRecords()
        {
            using (SqlConnection con = DB.GetConnection())
            {
                string query = @"
                    SELECT
                        w.WorkRecordID,
                        e.LastName + ' ' + e.FirstName AS [Сотрудник],
                        w.WorkDate AS [Дата],
                        COALESCE(wt.WorkTypeName, w.WorkDescription)
                            AS [Вид работы],
                        w.Comment AS [Комментарий],
                        w.Quantity AS [Количество],
                        w.UnitPrice AS [Цена за единицу],
                        w.Quantity * w.UnitPrice AS [Сумма]
                    FROM WorkRecords w
                    INNER JOIN Employees e
                        ON w.EmployeeID = e.EmployeeID
                    LEFT JOIN WorkTypes wt
                        ON w.WorkTypeID = wt.WorkTypeID
                    ORDER BY w.WorkDate DESC";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvWorkRecords.DataSource = dt;

                if (dgvWorkRecords.Columns["WorkRecordID"] != null)
                    dgvWorkRecords.Columns["WorkRecordID"].Visible = false;
            }
        }

        private int GetSelectedID()
        {
            if (dgvWorkRecords.CurrentRow == null)
                return 0;

            return Convert.ToInt32(
                dgvWorkRecords.CurrentRow.Cells["WorkRecordID"].Value);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (WorkRecordEditForm f = new WorkRecordEditForm())
            {
                if (f.ShowDialog() == DialogResult.OK)
                {
                    SaveRecord(f, 0);
                    LoadRecords();
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            int id = GetSelectedID();

            if (id == 0)
            {
                MessageBox.Show("Выберите работу.");
                return;
            }

            using (WorkRecordEditForm f = new WorkRecordEditForm(id))
            {
                if (f.ShowDialog() == DialogResult.OK)
                {
                    SaveRecord(f, id);
                    LoadRecords();
                }
            }
        }

        private void SaveRecord(WorkRecordEditForm f, int id)
        {
            using (SqlConnection con = DB.GetConnection())
            {
                string query = id == 0
                    ? @"
                        INSERT INTO WorkRecords
                        (
                            EmployeeID,
                            WorkDate,
                            WorkDescription,
                            WorkTypeID,
                            Comment,
                            Quantity,
                            UnitPrice
                        )
                        VALUES
                        (
                            @employee,
                            @date,
                            @description,
                            @workType,
                            @comment,
                            @quantity,
                            @price
                        )"
                    : @"
                        UPDATE WorkRecords SET
                            EmployeeID = @employee,
                            WorkDate = @date,
                            WorkDescription = @description,
                            WorkTypeID = @workType,
                            Comment = @comment,
                            Quantity = @quantity,
                            UnitPrice = @price
                        WHERE WorkRecordID = @id";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@employee", f.EmployeeID);
                cmd.Parameters.AddWithValue("@date", f.WorkDate.Date);
                cmd.Parameters.AddWithValue("@description", f.WorkDescription);
                cmd.Parameters.AddWithValue("@workType", f.WorkTypeID);

                cmd.Parameters.AddWithValue(
                    "@comment",
                    string.IsNullOrWhiteSpace(f.Comment)
                        ? (object)DBNull.Value
                        : f.Comment);

                cmd.Parameters.AddWithValue("@quantity", f.Quantity);
                cmd.Parameters.AddWithValue("@price", f.UnitPrice);

                if (id != 0)
                    cmd.Parameters.AddWithValue("@id", id);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int id = GetSelectedID();

            if (id == 0)
            {
                MessageBox.Show("Выберите работу.");
                return;
            }

            if (MessageBox.Show(
                "Удалить запись о выполненной работе?",
                "Подтверждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            using (SqlConnection con = DB.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM WorkRecords WHERE WorkRecordID = @id", con);

                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                cmd.ExecuteNonQuery();
            }

            LoadRecords();
        }

        private void btnWorkTypes_Click(object sender, EventArgs e)
        {
            using (WorkTypesForm f = new WorkTypesForm()) 
                f.ShowDialog();
        }
    }
}
