using PayrollSystem.Data;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Xml.Linq;

namespace PayrollSystem.Forms
{
    public partial class AdvanceForm : Form
    {
        public AdvanceForm()
        {
            InitializeComponent();

            cmbEmployee.DropDownStyle =
                ComboBoxStyle.DropDownList;

            dtpAdvanceDate.Value = DateTime.Today;

            dtpPeriodStart.Value = new DateTime(
                DateTime.Today.Year,
                DateTime.Today.Month,
                1);

            dtpPeriodEnd.Value = new DateTime(
                DateTime.Today.Year,
                DateTime.Today.Month,
                DateTime.DaysInMonth(
                    DateTime.Today.Year,
                    DateTime.Today.Month));

            btnSave.Click += btnSave_Click;
            btnCancel.Click += (s, e) =>
            {
                DialogResult = DialogResult.Cancel;
                Close();
            };

            LoadEmployees();
        }

        private void LoadEmployees()
        {
            using (SqlConnection con = DB.GetConnection())
            {
                string query = @"SELECT EmployeeID,
                     LastName + ' ' + FirstName AS FullName
              FROM Employees
              ORDER BY LastName";

                SqlDataAdapter da =
                    new SqlDataAdapter(query, con);

                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbEmployee.DataSource = dt;
                cmbEmployee.DisplayMember = "FullName";
                cmbEmployee.ValueMember = "EmployeeID";
            }
        }

        public void SetSelectedEmployee(
    int employeeID,
    DateTime periodStart,
    DateTime periodEnd)
        {
            dtpPeriodStart.Value = periodStart;
            dtpPeriodEnd.Value = periodEnd;
            dtpAdvanceDate.Value = DateTime.Today;

            cmbEmployee.SelectedValue = employeeID;

            if (cmbEmployee.SelectedValue == null ||
                Convert.ToInt32(cmbEmployee.SelectedValue) != employeeID)
            {
                MessageBox.Show(
                    "Не удалось выбрать сотрудника. Возможно, он неактивен.");
                return;
            }

            // Загружаем общую сумму авансов за выбранный период
            using (SqlConnection con = DB.GetConnection())
            {
                string query = @"
            SELECT ISNULL(SUM(Amount), 0)
            FROM Advances
            WHERE EmployeeID = @employee
              AND PeriodStart = @start
              AND PeriodEnd = @end";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@employee", SqlDbType.Int).Value = employeeID;
                    cmd.Parameters.Add("@start", SqlDbType.Date).Value = periodStart.Date;
                    cmd.Parameters.Add("@end", SqlDbType.Date).Value = periodEnd.Date;

                    con.Open();

                    decimal advanceAmount = Convert.ToDecimal(cmd.ExecuteScalar());

                    txtAmount.Text = advanceAmount.ToString("0.00");
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            decimal amount;

            if (cmbEmployee.SelectedValue == null)
            {
                MessageBox.Show("Выберите сотрудника.");
                return;
            }

            if (!decimal.TryParse(txtAmount.Text, out amount) || amount <= 0)
            {
                MessageBox.Show("Введите корректную сумму аванса.");
                return;
            }

            DateTime start = dtpPeriodStart.Value.Date;
            DateTime end = dtpPeriodEnd.Value.Date;

            if (start > end)
            {
                MessageBox.Show("Начало периода не может быть позже окончания.");
                return;
            }

            int employeeID = Convert.ToInt32(cmbEmployee.SelectedValue);

            try
            {
                using (SqlConnection con = DB.GetConnection())
                {
                    con.Open();

                    using (SqlTransaction transaction = con.BeginTransaction())
                    {
                        try
                        {
                            string saveQuery = @"
                        IF EXISTS
                        (
                            SELECT 1
                            FROM Advances
                            WHERE EmployeeID = @employee
                              AND PeriodStart = @start
                              AND PeriodEnd = @end
                        )
                        BEGIN
                            UPDATE Advances
                            SET Amount = @amount,
                                AdvanceDate = @date,
                                Comment = @comment
                            WHERE EmployeeID = @employee
                              AND PeriodStart = @start
                              AND PeriodEnd = @end;
                        END
                        ELSE
                        BEGIN
                            INSERT INTO Advances
                            (
                                EmployeeID,
                                AdvanceDate,
                                PeriodStart,
                                PeriodEnd,
                                Amount,
                                Comment
                            )
                            VALUES
                            (
                                @employee,
                                @date,
                                @start,
                                @end,
                                @amount,
                                @comment
                            );
                        END";

                            using (SqlCommand cmd = new SqlCommand(
                                saveQuery, con, transaction))
                            {
                                cmd.Parameters.Add("@employee", SqlDbType.Int).Value =
                                    employeeID;

                                cmd.Parameters.Add("@date", SqlDbType.Date).Value =
                                    dtpAdvanceDate.Value.Date;

                                cmd.Parameters.Add("@start", SqlDbType.Date).Value =
                                    start;

                                cmd.Parameters.Add("@end", SqlDbType.Date).Value =
                                    end;

                                SqlParameter amountParameter =
                                    cmd.Parameters.Add("@amount", SqlDbType.Decimal);

                                amountParameter.Precision = 18;
                                amountParameter.Scale = 2;
                                amountParameter.Value = amount;

                                cmd.Parameters.Add("@comment", SqlDbType.NVarChar).Value =
                                    string.IsNullOrWhiteSpace(txtComment.Text)
                                        ? (object)DBNull.Value
                                        : txtComment.Text.Trim();

                                cmd.ExecuteNonQuery();
                            }

                            // Синхронизация с расчётом зарплаты
                            string updatePayrollQuery = @"
                        UPDATE Payroll
                        SET
                            AdvanceAmount = @amount,
                            NetSalary = TotalSalary - TaxAmount - @amount
                        WHERE EmployeeID = @employee
                          AND PeriodStart = @start
                          AND PeriodEnd = @end
                          AND ISNULL(Status, '') <> N'Утверждено'";

                            using (SqlCommand updateCmd = new SqlCommand(
                                updatePayrollQuery, con, transaction))
                            {
                                updateCmd.Parameters.Add("@employee", SqlDbType.Int).Value =
                                    employeeID;

                                updateCmd.Parameters.Add("@start", SqlDbType.Date).Value =
                                    start;

                                updateCmd.Parameters.Add("@end", SqlDbType.Date).Value =
                                    end;

                                SqlParameter amountParam =
                                    updateCmd.Parameters.Add("@amount", SqlDbType.Decimal);

                                amountParam.Precision = 18;
                                amountParam.Scale = 2;
                                amountParam.Value = amount;

                                updateCmd.ExecuteNonQuery();
                            }

                            transaction.Commit();
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }

                MessageBox.Show(
                    "Аванс сохранён. Сумма в расчёте зарплаты обновлена.");

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка сохранения аванса: " + ex.Message);
            }
        }
    }
}