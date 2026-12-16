
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using PayrollSystem.Data;

namespace PayrollSystem
{
    public partial class WorkTypesForm : Form
    {
        public WorkTypesForm()
        {
            InitializeComponent();

            btnAdd.Click += btnAdd_Click;
            btnEdit.Click += btnEdit_Click;
            btnDelete.Click += btnDelete_Click;
            btnClose.Click += (s, e) => Close();

            dgvWorkTypes.ReadOnly = true;
            dgvWorkTypes.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvWorkTypes.MultiSelect = false;
            dgvWorkTypes.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dgvWorkTypes.AllowUserToAddRows = false;

            dgvWorkTypes.CellClick += dgvWorkTypes_CellClick;

            LoadWorkTypes();
        }

        private void LoadWorkTypes()
        {
            using (SqlConnection con = DB.GetConnection())
            {
                string query = @"
                    SELECT
                        WorkTypeID,
                        WorkTypeName AS [Вид работы],
                        Description AS [Описание]
                    FROM WorkTypes
                    ORDER BY WorkTypeName";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvWorkTypes.DataSource = dt;

                if (dgvWorkTypes.Columns["WorkTypeID"] != null)
                    dgvWorkTypes.Columns["WorkTypeID"].Visible = false;
            }
        }

        private int GetSelectedID()
        {
            if (dgvWorkTypes.CurrentRow == null)
                return 0;

            return Convert.ToInt32(
                dgvWorkTypes.CurrentRow.Cells["WorkTypeID"].Value);
        }

        private void dgvWorkTypes_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvWorkTypes.Rows[e.RowIndex];

            txtWorkTypeName.Text =
                Convert.ToString(row.Cells["Вид работы"].Value);

            txtDescription.Text =
                row.Cells["Описание"].Value == DBNull.Value
                    ? ""
                    : Convert.ToString(row.Cells["Описание"].Value);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string name = txtWorkTypeName.Text.Trim();
            string description = txtDescription.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Введите название вида работы.");
                txtWorkTypeName.Focus();
                return;
            }

            using (SqlConnection con = DB.GetConnection())
            {
                string query = @"
                    INSERT INTO WorkTypes
                        (WorkTypeName, Description)
                    VALUES
                        (@name, @description)";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.Add("@name", SqlDbType.NVarChar, 200).Value =
                    name;

                cmd.Parameters.Add("@description", SqlDbType.NVarChar, 500).Value =
                    string.IsNullOrWhiteSpace(description)
                        ? (object)DBNull.Value
                        : description;

                try
                {
                    con.Open();
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Вид работы добавлен.");
                    LoadWorkTypes();
                    ClearFields();
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 2627 || ex.Number == 2601)
                    {
                        MessageBox.Show(
                            "Вид работы с таким названием уже существует.");
                    }
                    else
                    {
                        MessageBox.Show(
                            "Ошибка при добавлении вида работы:\n" + ex.Message);
                    }
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            int id = GetSelectedID();

            if (id == 0)
            {
                MessageBox.Show("Выберите вид работы в таблице.");
                return;
            }

            string name = txtWorkTypeName.Text.Trim();
            string description = txtDescription.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Введите название вида работы.");
                txtWorkTypeName.Focus();
                return;
            }

            using (SqlConnection con = DB.GetConnection())
            {
                string query = @"
                    UPDATE WorkTypes
                    SET WorkTypeName = @name,
                        Description = @description
                    WHERE WorkTypeID = @id";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.Add("@name", SqlDbType.NVarChar, 200).Value =
                    name;

                cmd.Parameters.Add("@description", SqlDbType.NVarChar, 500).Value =
                    string.IsNullOrWhiteSpace(description)
                        ? (object)DBNull.Value
                        : description;

                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;

                try
                {
                    con.Open();
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Изменения сохранены.");
                    LoadWorkTypes();
                    ClearFields();
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 2627 || ex.Number == 2601)
                    {
                        MessageBox.Show(
                            "Вид работы с таким названием уже существует.");
                    }
                    else
                    {
                        MessageBox.Show(
                            "Ошибка при изменении вида работы:\n" + ex.Message);
                    }
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int id = GetSelectedID();

            if (id == 0)
            {
                MessageBox.Show("Выберите вид работы в таблице.");
                return;
            }

            if (MessageBox.Show(
                "Удалить выбранный вид работы?",
                "Подтверждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            using (SqlConnection con = DB.GetConnection())
            {
                string checkQuery = @"
                    SELECT COUNT(*)
                    FROM WorkRecords
                    WHERE WorkTypeID = @id";

                SqlCommand checkCmd = new SqlCommand(checkQuery, con);
                checkCmd.Parameters.Add("@id", SqlDbType.Int).Value = id;

                con.Open();

                int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                if (count > 0)
                {
                    MessageBox.Show(
                        "Нельзя удалить этот вид работы, так как он уже " +
                        "используется в записях о выполненных работах.");
                    return;
                }

                string deleteQuery = @"
                    DELETE FROM WorkTypes
                    WHERE WorkTypeID = @id";

                SqlCommand deleteCmd = new SqlCommand(deleteQuery, con);
                deleteCmd.Parameters.Add("@id", SqlDbType.Int).Value = id;

                deleteCmd.ExecuteNonQuery();

                MessageBox.Show("Вид работы удалён.");
            }

            LoadWorkTypes();
            ClearFields();
        }

        private void ClearFields()
        {
            txtWorkTypeName.Clear();
            txtDescription.Clear();

            dgvWorkTypes.ClearSelection();
            dgvWorkTypes.CurrentCell = null;

            txtWorkTypeName.Focus();
        }
    }
}
