using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using PayrollSystem.Data;

namespace PayrollSystem.Forms
{
    public partial class EmployeePlanForm : Form
    {
        private bool isChiefAccountant;

        public EmployeePlanForm(bool isChief)
        {
            InitializeComponent();

            cmbEmployee.DropDownStyle =
                ComboBoxStyle.DropDownList;


            isChiefAccountant = isChief;

            dtpMonth.Format = DateTimePickerFormat.Custom;
            dtpMonth.CustomFormat = "MMMM yyyy";
            dtpMonth.ShowUpDown = true;

            txtPlannedHours.Text = "0";
            txtPlannedQuantity.Text = "0";
            txtPlannedAmount.Text = "0";
            txtBonusPercent.Text = "10";

            txtBonusPercent.ReadOnly = !isChiefAccountant;

            btnSave.Click += btnSave_Click;
            btnCancel.Click += (s, e) =>
            {
                DialogResult = DialogResult.Cancel;
                Close();
            };

            LoadEmployees();

            cmbEmployee.SelectedIndexChanged += (s, e) => LoadPlanValues();
            dtpMonth.ValueChanged += (s, e) => LoadPlanValues();

            if (cmbEmployee.SelectedValue != null)
                LoadPlanValues();

        }

        
        private void LoadEmployees()
        {
            using (SqlConnection con = DB.GetConnection())
            {
                string query = @"
                    SELECT EmployeeID,
                           LastName + ' ' + FirstName AS FullName
                    FROM Employees
                    ORDER BY LastName, FirstName";

                SqlDataAdapter da =
                    new SqlDataAdapter(query, con);

                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbEmployee.DataSource = dt;
                cmbEmployee.DisplayMember = "FullName";
                cmbEmployee.ValueMember = "EmployeeID";
            }
        }

        private void LoadPlanValues()
        {
            if (cmbEmployee.SelectedValue == null)
                return;

            int employeeID;

            if (!int.TryParse(cmbEmployee.SelectedValue.ToString(), out employeeID))
                return;

            DateTime month = new DateTime(
                dtpMonth.Value.Year,
                dtpMonth.Value.Month,
                1);

            string query = @"
        SELECT
            ISNULL(ep.PlannedHours, pos.DefaultPlannedHours) AS PlannedHours,
            ISNULL(ep.PlannedQuantity, pos.DefaultPlannedQuantity) AS PlannedQuantity,
            ISNULL(ep.PlannedAmount, 0) AS PlannedAmount,
            ISNULL(ep.PremiumPercent, pos.DefaultPremiumPercent) AS PremiumPercent
        FROM Employees e
        INNER JOIN Positions pos
            ON e.PositionID = pos.PositionID
        LEFT JOIN EmployeePlans ep
            ON ep.EmployeeID = e.EmployeeID
           AND ep.PlanMonth = @month
        WHERE e.EmployeeID = @employee";

            try
            {
                using (SqlConnection con = DB.GetConnection())
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@employee", SqlDbType.Int).Value = employeeID;
                    cmd.Parameters.Add("@month", SqlDbType.Date).Value = month;

                    con.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            txtPlannedHours.Text =
                                Convert.ToDecimal(reader["PlannedHours"]).ToString("0.##");

                            txtPlannedQuantity.Text =
                                Convert.ToDecimal(reader["PlannedQuantity"]).ToString("0.##");

                            txtPlannedAmount.Text =
                                Convert.ToDecimal(reader["PlannedAmount"]).ToString("0.##");

                            txtBonusPercent.Text =
                                Convert.ToDecimal(reader["PremiumPercent"]).ToString("0.##");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка загрузки плана: " + ex.Message);
            }
        }



        private void btnSave_Click(object sender, EventArgs e)
        {
            decimal plannedHours;
            decimal plannedQuantity;
            decimal plannedAmount;
            decimal bonusPercent;

            if (cmbEmployee.SelectedValue == null)
            {
                MessageBox.Show("Выберите сотрудника.");
                return;
            }

            if (!decimal.TryParse(txtPlannedHours.Text, out plannedHours) ||
                !decimal.TryParse(txtPlannedQuantity.Text, out plannedQuantity) ||
                !decimal.TryParse(txtPlannedAmount.Text, out plannedAmount) ||
                !decimal.TryParse(txtBonusPercent.Text, out bonusPercent))
            {
                MessageBox.Show("Проверьте введённые числовые значения.");
                return;
            }

            if (plannedHours < 0 ||
                plannedQuantity < 0 ||
                plannedAmount < 0 ||
                bonusPercent < 0 ||
                bonusPercent > 100)
            {
                MessageBox.Show(
                    "Значения плана не могут быть отрицательными. " +
                    "Премия должна быть от 0 до 100%.");
                return;
            }

            int employeeID = Convert.ToInt32(cmbEmployee.SelectedValue);

            DateTime planMonth = new DateTime(
                dtpMonth.Value.Year,
                dtpMonth.Value.Month,
                1);

            DateTime nextMonth = planMonth.AddMonths(1);

            try
            {
                using (SqlConnection con = DB.GetConnection())
                {
                    con.Open();

                    using (SqlTransaction transaction = con.BeginTransaction())
                    {
                        try
                        {
                            string query = @"
                        DECLARE @effectivePremium DECIMAL(5,2);

                        IF @isChief = 1
                        BEGIN
                            SET @effectivePremium = @premium;
                        END
                        ELSE
                        BEGIN
                            SELECT @effectivePremium =
                                ISNULL(pos.DefaultPremiumPercent, 10)
                            FROM Employees e
                            INNER JOIN Positions pos
                                ON e.PositionID = pos.PositionID
                            WHERE e.EmployeeID = @employee;
                        END;

                        IF @effectivePremium IS NULL
                            SET @effectivePremium = 10;

                        IF EXISTS
                        (
                            SELECT 1
                            FROM EmployeePlans
                            WHERE EmployeeID = @employee
                              AND PlanMonth = @month
                        )
                        BEGIN
                            UPDATE EmployeePlans
                            SET PlannedHours = @hours,
                                PlannedQuantity = @quantity,
                                PlannedAmount = @amount,
                                PremiumPercent =
                                    CASE
                                        WHEN @isChief = 1
                                            THEN @effectivePremium
                                        ELSE PremiumPercent
                                    END
                            WHERE EmployeeID = @employee
                              AND PlanMonth = @month;
                        END
                        ELSE
                        BEGIN
                            INSERT INTO EmployeePlans
                            (
                                EmployeeID,
                                PlanMonth,
                                PlannedHours,
                                PlannedQuantity,
                                PlannedAmount,
                                PremiumPercent
                            )
                            VALUES
                            (
                                @employee,
                                @month,
                                @hours,
                                @quantity,
                                @amount,
                                @effectivePremium
                            );
                        END;

                        -- Обновляем часы плана для всех неутверждённых ведомостей.
                        UPDATE Payroll
                        SET PlannedHours = @hours
                        WHERE EmployeeID = @employee
                          AND PeriodStart >= @month
                          AND PeriodStart < @nextMonth
                          AND ISNULL(Status, '') <> N'Утверждено';

                        -- Процент премии и начисления пересчитывает
                        -- только главный бухгалтер.
                        IF @isChief = 1
                        BEGIN
                            UPDATE Payroll
                            SET PremiumPercent = @effectivePremium,
                                Bonus = ROUND(
                                    (ISNULL(PositionSalary, 0) +
                                     ISNULL(TimeSalary, 0) +
                                     ISNULL(PieceSalary, 0))
                                    * @effectivePremium / 100.0, 2
                                ),
                                TotalSalary =
                                    ISNULL(PositionSalary, 0) +
                                    ISNULL(TimeSalary, 0) +
                                    ISNULL(PieceSalary, 0) +
                                    ROUND(
                                        (ISNULL(PositionSalary, 0) +
                                         ISNULL(TimeSalary, 0) +
                                         ISNULL(PieceSalary, 0))
                                        * @effectivePremium / 100.0, 2
                                    )
                            WHERE EmployeeID = @employee
                              AND PeriodStart >= @month
                              AND PeriodStart < @nextMonth
                              AND ISNULL(Status, '') <> N'Утверждено';

                            UPDATE Payroll
                            SET TaxAmount = ROUND(TotalSalary * 0.13, 2),
                                NetSalary =
                                    TotalSalary -
                                    ROUND(TotalSalary * 0.13, 2) -
                                    ISNULL(AdvanceAmount, 0)
                            WHERE EmployeeID = @employee
                              AND PeriodStart >= @month
                              AND PeriodStart < @nextMonth
                              AND ISNULL(Status, '') <> N'Утверждено';
                        END;
                    ";

                            using (SqlCommand cmd = new SqlCommand(
                                query, con, transaction))
                            {
                                cmd.Parameters.Add("@employee", SqlDbType.Int).Value =
                                    employeeID;

                                cmd.Parameters.Add("@month", SqlDbType.Date).Value =
                                    planMonth;

                                cmd.Parameters.Add("@nextMonth", SqlDbType.Date).Value =
                                    nextMonth;

                                SqlParameter hoursParameter =
                                    cmd.Parameters.Add("@hours", SqlDbType.Decimal);
                                hoursParameter.Precision = 10;
                                hoursParameter.Scale = 2;
                                hoursParameter.Value = plannedHours;

                                SqlParameter quantityParameter =
                                    cmd.Parameters.Add("@quantity", SqlDbType.Decimal);
                                quantityParameter.Precision = 12;
                                quantityParameter.Scale = 2;
                                quantityParameter.Value = plannedQuantity;

                                SqlParameter amountParameter =
                                    cmd.Parameters.Add("@amount", SqlDbType.Decimal);
                                amountParameter.Precision = 18;
                                amountParameter.Scale = 2;
                                amountParameter.Value = plannedAmount;

                                SqlParameter premiumParameter =
                                    cmd.Parameters.Add("@premium", SqlDbType.Decimal);
                                premiumParameter.Precision = 5;
                                premiumParameter.Scale = 2;
                                premiumParameter.Value = bonusPercent;

                                cmd.Parameters.Add("@isChief", SqlDbType.Bit).Value =
                                    isChiefAccountant;

                                cmd.ExecuteNonQuery();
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
                    "План сохранён. Данные неутверждённых ведомостей синхронизированы.");

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка сохранения плана: " + ex.Message);
            }
        }

        public void SetSelectedEmployee(int employeeID, DateTime periodStart)
        {
            dtpMonth.Value = new DateTime(
                periodStart.Year,
                periodStart.Month,
                1);

            cmbEmployee.SelectedValue = employeeID;

            LoadPlanValues();
        }
    }
}