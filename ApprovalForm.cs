
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using PayrollSystem.Data;

namespace PayrollSystem.Forms
{
    public partial class ApprovalForm : Form
    {
        private int userID;
        private string userRole;

        public ApprovalForm(int userID, string role)
        {
            InitializeComponent();

            this.userID = userID;
            this.userRole = role;

            btnApprove.Click += btnApprove_Click;
            btnReject.Click += btnReject_Click;
            btnRefresh.Click += (s, e) => LoadApproval();
            btnClose.Click += (s, e) => Close();

            dgvApproval.ReadOnly = true;
            dgvApproval.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvApproval.MultiSelect = false;
            dgvApproval.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            bool isChief = userRole == "Главный бухгалтер";

            btnApprove.Visible = isChief;
            btnReject.Visible = isChief;

            LoadApproval();
        }

        private void LoadApproval()
        {
            using (SqlConnection con = DB.GetConnection())
            {
                string query = @"
                    SELECT
                        p.PayrollID,
                        e.LastName + ' ' + e.FirstName AS [Сотрудник],
                        p.PeriodStart AS [Начало периода],
                        p.PeriodEnd AS [Конец периода],
                        p.TotalSalary AS [Итоговая зарплата],
                        p.CalculationDate AS [Дата расчёта],
                        p.Status AS [Статус]
                    FROM Payroll p
                    INNER JOIN Employees e
                        ON p.EmployeeID = e.EmployeeID
                    WHERE p.Status = N'На проверке'
                    ORDER BY p.CalculationDate";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvApproval.DataSource = dt;

                if (dgvApproval.Columns["PayrollID"] != null)
                    dgvApproval.Columns["PayrollID"].Visible = false;
            }
        }

        private int GetSelectedID()
        {
            if (dgvApproval.CurrentRow == null)
                return 0;

            return Convert.ToInt32(
                dgvApproval.CurrentRow.Cells["PayrollID"].Value);
        }

        private void UpdateStatus(string status)
        {
            if (userRole != "Главный бухгалтер")
            {
                MessageBox.Show(
                    "У вас нет прав на утверждение ведомостей.");
                return;
            }

            int id = GetSelectedID();

            if (id == 0)
            {
                MessageBox.Show("Выберите ведомость.");
                return;
            }

            string message = status == "Утверждено"
                ? "Утвердить выбранную ведомость?"
                : "Отклонить выбранную ведомость?";

            if (MessageBox.Show(message, "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                != DialogResult.Yes)
                return;

            using (SqlConnection con = DB.GetConnection())
            {
                string query = @"
                    UPDATE Payroll
                    SET Status = @status,
                        ApprovedBy = @user,
                        ApprovalDate = GETDATE()
                    WHERE PayrollID = @id
                      AND Status = N'На проверке'";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@status", status);
                cmd.Parameters.AddWithValue("@user", userID);
                cmd.Parameters.AddWithValue("@id", id);

                con.Open();

                int affected = cmd.ExecuteNonQuery();

                if (affected == 0)
                    MessageBox.Show("Ведомость уже обработана или не найдена.");
                else
                    MessageBox.Show("Статус ведомости изменён.");
            }

            LoadApproval();
        }

        private void btnApprove_Click(object sender, EventArgs e)
        {
            UpdateStatus("Утверждено");
        }

        private void btnReject_Click(object sender, EventArgs e)
        {
            UpdateStatus("Отклонено");
        }
    }
}
