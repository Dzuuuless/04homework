using ClosedXML.Excel;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Tables;
using MigraDoc.Rendering;
using PayrollSystem.Data;
using PdfSharp;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Windows.Forms;
using UglyToad.PdfPig;
using System.Text.RegularExpressions;




namespace PayrollSystem.Forms
{
    public partial class PayrollForm : Form
    {
        private int userID;
        private string userRole;
        private DataTable payrollTable;

        public PayrollForm(int userID, string role)
        {
            InitializeComponent();


            this.userID = userID;
            this.userRole = role;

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

            // обработчики кнопок
            btnCalculate.Click += btnCalculate_Click;
            btnRefresh.Click += (s, e) => LoadPayroll();
            btnReportPdf.Click += btnReportPdf_Click;
            btnReportWord.Click += btnReportWord_Click;
            btnImportExcel.Click += btnImportExcel_Click;
            btnImportPdf.Click += btnImportPdf_Click;
            btnImportWord.Click += btnImportWord_Click;
            btnClose.Click += (s, e) => Close();
            btnReportExcel.Click += btnReportExcel_Click;
            btnSearchEmployee.Click += btnSearchEmployee_Click;
            cmbEmployeeRoleFilter.SelectedIndexChanged += (s, e) => ApplyPayrollFilters();
            btnSavePayrollChanges.Click += btnSavePayrollChanges_Click;
            btnAdvancePdf.Click += btnAdvancePdf_Click;
            btnAdvanceExcel.Click += btnAdvanceExcel_Click;
            btnAdvanceWord.Click += btnAdvanceWord_Click;
            btnSalaryPdf.Click += btnSalaryPdf_Click;
            btnSalaryExcel.Click += btnSalaryExcel_Click;
            btnSalaryWord.Click += btnSalaryWord_Click;

            // сортировка с показанием текста от роли (Глав Бух) по id и флаг "isChiefAccountant"
            bool isChiefAccountant = userRole == "Главный бухгалтер";
            dgvPayroll.ReadOnly = !isChiefAccountant;
            btnSavePayrollChanges.Visible = isChiefAccountant;

            dgvPayroll.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvPayroll.MultiSelect = false;
            dgvPayroll.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            LoadPayroll();
        }

        // Загрузка расчётных ведомостей
        private void LoadPayroll()
        {
            using (SqlConnection con = DB.GetConnection())
            {

                // выборка (без статуса) лишний
                string query = @"
                    SELECT
                        p.PayrollID,
                        p.EmployeeID AS [EmployeeID],
                        e.PositionID AS [PositionID],
                        p.PeriodStart AS [PeriodStart],
                        e.LastName + ' ' + e.FirstName AS [Сотрудник],
                        p.PeriodEnd AS [PeriodEnd],
                        p.HoursWorked AS [Часы],
                        p.OvertimeHours AS [Сверхурочные],
                        p.WorkAmount AS [Сумма работ],
                        p.PlannedHours AS [План часов],
                        p.PlanCompletionPercent AS [Выполнение плана, %],
                        p.TimeSalary AS [Повременная часть],
                        p.PositionSalary AS [Оклад],
                        p.PieceSalary AS [Сдельная часть],
                        p.Bonus AS [Премия],
                        p.TotalSalary AS [Начислено],
                        p.TaxAmount AS [НДФЛ],
                        p.AdvanceAmount AS [Аванс],
                        p.NetSalary AS [К выплате],
                        p.Status AS [Статус]
                    FROM Payroll p
                    INNER JOIN Employees e
                        ON p.EmployeeID = e.EmployeeID
                    ORDER BY p.CalculationDate DESC";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();

                //метод .Fill < параметр
                da.Fill(dt);
                payrollTable = dt;
                dgvPayroll.DataSource = new DataView(payrollTable);
                dgvPayroll.Columns["PeriodEnd"].HeaderText = "Конец периода";

                // методы-фильтры с заходом
                LoadPositionFilter();
                ApplyPayrollFilters();

                //в зависимости от роли показываются те или иные столбцы
                if (dgvPayroll.Columns["PayrollID"] != null) dgvPayroll.Columns["PayrollID"].Visible = false;
                if (dgvPayroll.Columns["PositionID"] != null) dgvPayroll.Columns["PositionID"].Visible = false;
                if (dgvPayroll.Columns["EmployeeID"] != null)
                    dgvPayroll.Columns["EmployeeID"].Visible = false;

                if (dgvPayroll.Columns["PeriodStart"] != null)
                    dgvPayroll.Columns["PeriodStart"].Visible = false;

                // редактирование имеет только Глав Бух
                bool canEdit = userRole == "Главный бухгалтер";
                //перебор строк
                foreach (DataGridViewColumn column in dgvPayroll.Columns)
                    column.ReadOnly = true;
                string[] editableColumns = { "Часы", "Сверхурочные", "Сумма работ", "План часов", "Выполнение плана, %", "Повременная часть", "Оклад", "Сдельная часть", "Премия", "Начислено", "НДФЛ", "Аванс", "К выплате" };
                if (canEdit)
                    foreach (string columnName in editableColumns)
                        if (dgvPayroll.Columns[columnName] != null)
                            dgvPayroll.Columns[columnName].ReadOnly = false;
            }
        }
        // фильтр позиции (идет и в поиск)
        private void LoadPositionFilter()
        {


            using (SqlConnection con = DB.GetConnection())
            using (SqlDataAdapter da = new SqlDataAdapter(
                "SELECT PositionID, PositionName FROM Positions ORDER BY PositionName", con))
            {
                DataTable positions = new DataTable();
                da.Fill(positions);
                DataRow allRow = positions.NewRow();
                allRow["PositionID"] = 0;
                allRow["PositionName"] = "Все должности";
                positions.Rows.InsertAt(allRow, 0);
                cmbEmployeeRoleFilter.DisplayMember = "PositionName";
                cmbEmployeeRoleFilter.ValueMember = "PositionID";
                cmbEmployeeRoleFilter.DataSource = positions;
            }
        }


        private void ApplyPayrollFilters()
        {
            if (payrollTable == null || dgvPayroll.DataSource == null) return;
            string search = txtSearchEmployee.Text.Trim().Replace("'", "''");
            int positionID = 0;
            if (cmbEmployeeRoleFilter.SelectedValue != null)
                int.TryParse(cmbEmployeeRoleFilter.SelectedValue.ToString(), out positionID);

            string filter = "";
            if (!string.IsNullOrEmpty(search))
                filter = "[Сотрудник] LIKE '%" + search + "%'";
            if (positionID > 0)
            {
                // PositionID добавляется отдельным скрытым полем в загрузке (под обработчик)
                string positionFilter = "[PositionID] = " + positionID;
                filter = string.IsNullOrEmpty(filter) ? positionFilter : "(" + filter + ") AND " + positionFilter;
            }
            DataView view = dgvPayroll.DataSource as DataView;
            if (view != null) view.RowFilter = filter;
        }

        // Поиск с примененным фильтром
        private void btnSearchEmployee_Click(object sender, EventArgs e)
        {
            ApplyPayrollFilters();
        }


        // Сохранение изменений в таблице (только Глав Бух)

        private void btnSavePayrollChanges_Click(object sender, EventArgs e)
        {
            if (userRole != "Главный бухгалтер")
            {
                MessageBox.Show("Редактирование доступно только главному бухгалтеру.");
                return;
            }

            dgvPayroll.EndEdit();

            if (dgvPayroll.DataSource != null)
                BindingContext[dgvPayroll.DataSource].EndCurrentEdit();

            if (payrollTable == null)
                return;

            string[] columns =
            {
        "Часы", "Сверхурочные", "Сумма работ", "План часов",
        "Выполнение плана, %", "Повременная часть", "Оклад",
        "Сдельная часть", "Премия", "Начислено", "НДФЛ",
        "Аванс", "К выплате"
    };

            string[] fields =
            {
        "HoursWorked", "OvertimeHours", "WorkAmount", "PlannedHours",
        "PlanCompletionPercent", "TimeSalary", "PositionSalary",
        "PieceSalary", "Bonus", "TotalSalary", "TaxAmount",
        "AdvanceAmount", "NetSalary"
    };

            string assignments = string.Join(
                ", ",
                fields.Select((field, index) => field + " = @p" + index));

            int saved = 0;

            try
            {
                using (SqlConnection con = DB.GetConnection())
                {
                    con.Open();

                    using (SqlTransaction transaction = con.BeginTransaction())
                    {
                        try
                        {
                            foreach (DataRow row in payrollTable.Rows)
                            {
                                if (row.RowState != DataRowState.Modified)
                                    continue;

                                int payrollID = Convert.ToInt32(row["PayrollID"]);

                                int employeeID;
                                DateTime periodStart;
                                decimal premiumPercent;

                                string infoQuery = @"
                            SELECT EmployeeID, PeriodStart, PremiumPercent
                            FROM Payroll
                            WHERE PayrollID = @id";

                                using (SqlCommand infoCmd = new SqlCommand(
                                    infoQuery, con, transaction))
                                {
                                    infoCmd.Parameters.Add("@id", SqlDbType.Int).Value = payrollID;

                                    using (SqlDataReader reader = infoCmd.ExecuteReader())
                                    {
                                        if (!reader.Read())
                                            throw new Exception(
                                                "Не удалось получить данные ведомости ID " + payrollID);

                                        employeeID = Convert.ToInt32(reader["EmployeeID"]);
                                        periodStart = Convert.ToDateTime(reader["PeriodStart"]);
                                        premiumPercent = Convert.ToDecimal(reader["PremiumPercent"]);
                                    }
                                }

                                decimal[] values = new decimal[fields.Length];

                                for (int i = 0; i < fields.Length; i++)
                                {
                                    object value = row[columns[i]];

                                    if (value == null ||
                                        value == DBNull.Value ||
                                        !decimal.TryParse(
                                            value.ToString(),
                                            NumberStyles.Any,
                                            CultureInfo.CurrentCulture,
                                            out values[i]))
                                    {
                                        throw new Exception(
                                            "Некорректное значение в столбце «" +
                                            columns[i] +
                                            "» у ведомости ID " + payrollID + ".");
                                    }
                                }

                                decimal plannedHours = values[3];
                                decimal salaryBase = values[5] + values[6] + values[7];
                                decimal bonusAmount = values[8];

                                if (salaryBase == 0 && bonusAmount != 0)
                                {
                                    throw new Exception(
                                        "Нельзя определить процент премии для ведомости ID " +
                                        payrollID + ": сумма оклада, повременной и сдельной частей равна нулю.");
                                }

                                if (salaryBase == 0)
                                    premiumPercent = 0;
                                else
                                    premiumPercent = decimal.Round(
                                        bonusAmount / salaryBase * 100m,
                                        2,
                                        MidpointRounding.AwayFromZero);

                                string updatePayroll = @"
                                    UPDATE Payroll
                                    SET " + assignments + @",
                                        PremiumPercent = @premiumPercent
                                    WHERE PayrollID = @id
                                      AND Status <> N'Утверждено';";

                                using (SqlCommand cmd = new SqlCommand(
                                    updatePayroll, con, transaction))
                                {
                                    for (int i = 0; i < fields.Length; i++)
                                    {
                                        SqlParameter parameter =
                                            cmd.Parameters.Add("@p" + i, SqlDbType.Decimal);

                                        parameter.Precision = 18;
                                        parameter.Scale = 2;
                                        parameter.Value = values[i];
                                    }

                                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = payrollID;

                                    SqlParameter premiumPercentParam =
                                      cmd.Parameters.Add("@premiumPercent", SqlDbType.Decimal);

                                    premiumPercentParam.Precision = 5;
                                    premiumPercentParam.Scale = 2;
                                    premiumPercentParam.Value = premiumPercent;

                                    int affected = cmd.ExecuteNonQuery();

                                    if (affected == 0)
                                    {
                                        throw new Exception(
                                            "Ведомость ID " + payrollID +
                                            " не найдена или уже не находится на проверке. " +
                                            "Изменения не сохранены.");
                                    }
                                }

                                string syncPlanQuery = @"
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
                                    PremiumPercent = @premium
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
                                SELECT
                                    @employee,
                                    @month,
                                    @hours,
                                    ISNULL(pos.DefaultPlannedQuantity, 0),
                                    0,
                                    @premium
                                FROM Employees e
                                INNER JOIN Positions pos
                                    ON e.PositionID = pos.PositionID
                                WHERE e.EmployeeID = @employee;
                            END;";



                                using (SqlCommand syncCmd = new SqlCommand(
                                    syncPlanQuery, con, transaction))
                                {
                                    syncCmd.Parameters.Add("@employee", SqlDbType.Int).Value =
                                        employeeID;

                                    syncCmd.Parameters.Add("@month", SqlDbType.Date).Value =
                                        new DateTime(periodStart.Year, periodStart.Month, 1);

                                    SqlParameter hoursParam =
                                        syncCmd.Parameters.Add("@hours", SqlDbType.Decimal);

                                    hoursParam.Precision = 10;
                                    hoursParam.Scale = 2;
                                    hoursParam.Value = plannedHours;

                                    SqlParameter premiumParam =
                                        syncCmd.Parameters.Add("@premium", SqlDbType.Decimal);

                                    premiumParam.Precision = 5;
                                    premiumParam.Scale = 2;
                                    premiumParam.Value = premiumPercent;

                                    syncCmd.ExecuteNonQuery();
                                }

                                saved++;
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
                    saved == 0
                        ? "Изменений нет."
                        : "Изменения сохранены. Ведомостей обновлено: " + saved +
                          ". Данные плана синхронизированы.");

                LoadPayroll();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message);
            }
        }


        private DataTable LoadSpecialPayrollReport(DateTime start, DateTime end, bool advancesOnly)
        {
            string status = userRole == "Главный бухгалтер" ? "Утверждено" : "На проверке";
            string query = advancesOnly ? @"
                SELECT e.LastName + N' ' + e.FirstName AS [Сотрудник], pos.PositionName AS [Должность],
                       p.PeriodStart AS [Начало периода], p.PeriodEnd AS [Конец периода],
                       p.AdvanceAmount AS [Аванс], p.Status AS [Статус]
                FROM Payroll p JOIN Employees e ON e.EmployeeID=p.EmployeeID
                LEFT JOIN Positions pos ON pos.PositionID=e.PositionID
                WHERE p.PeriodStart=@start AND p.PeriodEnd=@end AND p.Status=@status
                ORDER BY e.LastName,e.FirstName" : @"
                SELECT e.LastName + N' ' + e.FirstName AS [Сотрудник], pos.PositionName AS [Должность],
                       p.PeriodStart AS [Начало периода], p.PeriodEnd AS [Конец периода],
                       p.PositionSalary AS [Оклад], p.TimeSalary AS [Повременная часть],
                       p.PieceSalary AS [Сдельная часть], p.Bonus AS [Премия],
                       p.TotalSalary AS [Начислено], p.TaxAmount AS [НДФЛ],
                       p.NetSalary + p.AdvanceAmount AS [К выплате без вычета аванса], p.Status AS [Статус]
                FROM Payroll p JOIN Employees e ON e.EmployeeID=p.EmployeeID
                LEFT JOIN Positions pos ON pos.PositionID=e.PositionID
                WHERE p.PeriodStart=@start AND p.PeriodEnd=@end AND p.Status=@status
                ORDER BY e.LastName,e.FirstName";
            DataTable dt = new DataTable();
            using (SqlConnection con = DB.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.Add("@start", SqlDbType.Date).Value = start.Date;
                cmd.Parameters.Add("@end", SqlDbType.Date).Value = end.Date;
                cmd.Parameters.Add("@status", SqlDbType.NVarChar, 50).Value = status;
                using (SqlDataAdapter da = new SqlDataAdapter(cmd)) da.Fill(dt);
            }
            return dt;
        }

        private void ExportSpecialReport(bool advancesOnly)
        {
            DateTime start = dtpPeriodStart.Value.Date, end = dtpPeriodEnd.Value.Date;
            if (start > end) { MessageBox.Show("Некорректный период."); return; }
            DataTable dt = LoadSpecialPayrollReport(start, end, advancesOnly);
            if (dt.Rows.Count == 0) { MessageBox.Show("Нет данных для отчёта за выбранный период."); return; }
            ExportPayrollExcel(dt, start, end);
        }

        private void btnAdvanceReport_Click(object sender, EventArgs e) { ExportSpecialReport(true); }
        private void btnSalaryWithoutAdvanceReport_Click(object sender, EventArgs e) { ExportSpecialReport(false); }

        // Расчёт зарплаты
        private void btnCalculate_Click(object sender, EventArgs e)
        {
            DateTime start = dtpPeriodStart.Value.Date;
            DateTime end = dtpPeriodEnd.Value.Date;

            if (start > end)
            {
                MessageBox.Show(
                    "Начало периода не может быть позже окончания.");
                return;
            }

            // План задаётся на полный календарный месяц
            DateTime monthStart = new DateTime(
                start.Year, start.Month, 1);

            DateTime monthEnd = new DateTime(
                start.Year,
                start.Month,
                DateTime.DaysInMonth(start.Year, start.Month));

            if (start != monthStart || end != monthEnd)
            {
                MessageBox.Show(
                    "Для расчёта премии выберите полный календарный месяц.");
                return;
            }



            try
            {
                using (SqlConnection con = DB.GetConnection())
                {
                    con.Open();



                    string checkTimesheetQuery = @"
                            SELECT
                                COUNT(*)
                            FROM Timesheets
                            WHERE WorkDate >= @start
                              AND WorkDate < @endNext
                              AND IsConfirmed = 0";

                    using (SqlCommand checkTimesheet = new SqlCommand(
                        checkTimesheetQuery, con))
                    {
                        checkTimesheet.Parameters.AddWithValue("@start", start);
                        checkTimesheet.Parameters.AddWithValue("@endNext", end.AddDays(1));

                        int unconfirmed = Convert.ToInt32(
                            checkTimesheet.ExecuteScalar());

                        if (unconfirmed > 0)
                        {
                            MessageBox.Show(
                                "В выбранном периоде есть неподтверждённые записи табеля. " +
                                "Сначала подтвердите табель.",
                                "Расчёт невозможен",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);

                            return;
                        }
                    }

                    SqlTransaction transaction = con.BeginTransaction();

                    try
                    {
                        string employeeQuery = @"
                            SELECT
                                e.EmployeeID,
                                e.HourlyRate,
                                pt.PaymentTypeName,
                                pos.MonthlySalary
                            FROM Employees e
                            INNER JOIN PaymentTypes pt
                                ON e.PaymentTypeID = pt.PaymentTypeID
                            INNER JOIN Positions pos
                                ON e.PositionID = pos.PositionID
                            WHERE e.IsActive = 1";

                        DataTable employees = new DataTable();

                        using (SqlCommand cmd = new SqlCommand(
                            employeeQuery, con, transaction))
                        using (SqlDataAdapter da =
                            new SqlDataAdapter(cmd))
                        {
                            da.Fill(employees);
                        }

                        foreach (DataRow employee in employees.Rows)
                        {
                            int employeeID =
                                Convert.ToInt32(employee["EmployeeID"]);

                            decimal hourlyRate =
                                Convert.ToDecimal(employee["HourlyRate"]);

                            decimal positionSalary =
                                Convert.ToDecimal(employee["MonthlySalary"]);

                            string paymentType =
                                employee["PaymentTypeName"].ToString();

                            // Проверка существующей ведомости
                            string checkQuery = @"
                                SELECT COUNT(*)
                                FROM Payroll
                                WHERE EmployeeID = @employee
                                  AND PeriodStart = @start
                                  AND PeriodEnd = @end";

                            using (SqlCommand check = new SqlCommand(
                                checkQuery, con, transaction))
                            {
                                check.Parameters.AddWithValue(
                                    "@employee", employeeID);

                                check.Parameters.AddWithValue(
                                    "@start", start);

                                check.Parameters.AddWithValue(
                                    "@end", end);

                                if (Convert.ToInt32(
                                    check.ExecuteScalar()) > 0)
                                {
                                    continue;
                                }
                            }

                            decimal hours = 0;
                            decimal overtime = 0;
                            decimal workAmount = 0;
                            decimal actualQuantity = 0;

                            // Получаем часы и сверхурочные до 4 часов!!!
                            string timeQuery = @"
                                SELECT
                                    ISNULL(SUM(HoursWorked), 0),
                                    ISNULL(SUM(OvertimeHours), 0)
                                FROM Timesheets
                                WHERE EmployeeID = @employee
                                  AND WorkDate >= @start
                                  AND WorkDate < @endNext
                                  AND IsConfirmed = 1";

                            using (SqlCommand cmd = new SqlCommand(
                                timeQuery, con, transaction))
                            {
                                cmd.Parameters.AddWithValue(
                                    "@employee", employeeID);

                                cmd.Parameters.AddWithValue(
                                    "@start", start);

                                cmd.Parameters.AddWithValue(
                                    "@endNext", end.AddDays(1));

                                using (SqlDataReader r =
                                    cmd.ExecuteReader())
                                {
                                    if (r.Read())
                                    {
                                        hours = Convert.ToDecimal(r[0]);
                                        overtime = Convert.ToDecimal(r[1]);
                                    }
                                }
                            }

                            // Получаем сумму и количество выполненных работ
                            string workQuery = @"
                                SELECT
                                    ISNULL(SUM(Quantity * UnitPrice), 0),
                                    ISNULL(SUM(Quantity), 0)
                                FROM WorkRecords
                                WHERE EmployeeID = @employee
                                  AND WorkDate >= @start
                                  AND WorkDate < @endNext";

                            using (SqlCommand cmd = new SqlCommand(
                                workQuery, con, transaction))
                            {
                                cmd.Parameters.AddWithValue(
                                    "@employee", employeeID);

                                cmd.Parameters.AddWithValue(
                                    "@start", start);

                                cmd.Parameters.AddWithValue(
                                    "@endNext", end.AddDays(1));

                                using (SqlDataReader r =
                                    cmd.ExecuteReader())
                                {
                                    if (r.Read())
                                    {
                                        workAmount =
                                            Convert.ToDecimal(r[0]);

                                        actualQuantity =
                                            Convert.ToDecimal(r[1]);
                                    }
                                }
                            }

                            // Расчёт повременной и сдельной частей
                            decimal timeSalary = 0;
                            decimal pieceSalary = 0;

                            if (paymentType == "Повременная" ||
                                paymentType == "Комбинированная")
                            {
                                timeSalary =
                                    hourlyRate *
                                    (hours + overtime * 1.5m);
                            }

                            if (paymentType == "Сдельная" ||
                                paymentType == "Комбинированная")
                            {
                                pieceSalary = workAmount;
                            }

                            // Получаем план сотрудника на месяц
                            decimal plannedHours = 0;
                            decimal plannedQuantity = 0;
                            decimal plannedAmount = 0;
                            decimal premiumPercent = 0;

                            string planQuery = @"
                                SELECT
                                    PlannedHours,
                                    PlannedQuantity,
                                    PlannedAmount,
                                    PremiumPercent
                                FROM EmployeePlans
                                WHERE EmployeeID = @employee
                                  AND PlanMonth = @month";

                            using (SqlCommand cmd = new SqlCommand(
                                planQuery, con, transaction))
                            {
                                cmd.Parameters.AddWithValue(
                                    "@employee", employeeID);

                                cmd.Parameters.AddWithValue(
                                    "@month", monthStart);

                                using (SqlDataReader r =
                                    cmd.ExecuteReader())
                                {
                                    if (r.Read())
                                    {
                                        plannedHours =
                                            Convert.ToDecimal(r["PlannedHours"]);

                                        plannedQuantity =
                                            Convert.ToDecimal(r["PlannedQuantity"]);

                                        plannedAmount =
                                            Convert.ToDecimal(r["PlannedAmount"]);

                                        premiumPercent =
                                            Convert.ToDecimal(r["PremiumPercent"]);
                                    }
                                }
                            }

                            // Выполнение плана по часам
                            decimal hoursCompletion = 0;

                            if (plannedHours > 0)
                            {
                                // учитываем и переработки
                                hoursCompletion =
                                    (hours + overtime) /
                                    plannedHours * 100;
                            }

                            // Выполнение сдельного плана
                            decimal pieceCompletion = 0;

                            if (plannedAmount > 0)
                            {
                                pieceCompletion =
                                    workAmount / plannedAmount * 100;
                            }
                            else if (plannedQuantity > 0)
                            {

                                pieceCompletion =
                                    actualQuantity /
                                    plannedQuantity * 100;
                            }

                            // Итоговый процент выполнения плана
                            decimal completion = 0;

                            if (paymentType == "Повременная")
                            {
                                completion = hoursCompletion;
                            }
                            else if (paymentType == "Сдельная")
                            {
                                completion = pieceCompletion;
                            }
                            else if (paymentType == "Комбинированная")
                            {
                                if (plannedHours > 0 &&
                                    (plannedAmount > 0 ||
                                     plannedQuantity > 0))
                                {
                                    completion = Math.Min(
                                        hoursCompletion,
                                        pieceCompletion);
                                }
                                else if (plannedHours > 0)
                                {
                                    completion = hoursCompletion;
                                }
                                else if (plannedAmount > 0 ||
                                         plannedQuantity > 0)
                                {
                                    completion = pieceCompletion;
                                }
                            }

                            // Ограничиваем процент сверху 100% через Math.
                            decimal bonusCompletion =
                                Math.Min(completion, 100);

                            // Премия только при выполнении от 80%
                            decimal bonus = 0;

                            decimal baseSalary =
                                timeSalary + pieceSalary;

                            if (completion >= 80)
                            {
                                bonus =
                                    baseSalary *
                                    premiumPercent / 100 *
                                    bonusCompletion / 100;
                            }

                            // Начисленная зарплата до налога
                            decimal totalSalary =
                                positionSalary +
                                timeSalary +
                                pieceSalary +
                                bonus;

                            // НДФЛ 13% хардК без актуального 
                            decimal taxAmount =
                                totalSalary * 0.13m;

                            // Получаем авансы за расчётный период
                            decimal advanceAmount = 0;


                            // получение аванса через выборку
                            string advanceQuery = @"
                                SELECT ISNULL(SUM(Amount), 0)
                                FROM Advances
                                WHERE EmployeeID = @employee
                                  AND PeriodStart = @start
                                  AND PeriodEnd = @end";

                            using (SqlCommand cmd = new SqlCommand(
                                advanceQuery, con, transaction))
                            {
                                cmd.Parameters.AddWithValue(
                                    "@employee", employeeID);

                                cmd.Parameters.AddWithValue(
                                    "@start", start);

                                cmd.Parameters.AddWithValue(
                                    "@end", end);

                                advanceAmount =
                                    Convert.ToDecimal(
                                        cmd.ExecuteScalar());
                            }

                            // Сумма к выплате
                            decimal netSalary =
                                totalSalary -
                                taxAmount -
                                advanceAmount;

                            if (netSalary < 0)
                            {
                                MessageBox.Show(
                                    "Внимание: аванс сотрудника " +
                                    employeeID +
                                    " превышает сумму после налога.");
                            }

                            // Сохраняем ведомость
                            string insertQuery = @"
                                INSERT INTO Payroll
                                (
                                    EmployeeID,
                                    PeriodStart,
                                    PeriodEnd,
                                    HoursWorked,
                                    OvertimeHours,
                                    WorkAmount,
                                    PositionSalary,
                                    TimeSalary,
                                    PieceSalary,
                                    Bonus,
                                    TotalSalary,
                                    CalculatedBy,
                                    CalculationDate,
                                    Status,
                                    PlannedHours,
                                    PlanCompletionPercent,
                                    PremiumPercent,
                                    AdvanceAmount,
                                    TaxAmount,
                                    NetSalary
                                )
                                VALUES
                                (
                                    @employee,
                                    @start,
                                    @end,
                                    @hours,
                                    @overtime,
                                    @workAmount,
                                    @PositionSalary,
                                    @timeSalary,
                                    @pieceSalary,
                                    @bonus,
                                    @total,
                                    @user,
                                    GETDATE(),
                                    N'На проверке',
                                    @plannedHours,
                                    @completion,
                                    @premium,
                                    @advance,
                                    @tax,
                                    @net
                                )";

                            using (SqlCommand cmd = new SqlCommand(
                                insertQuery, con, transaction))
                            {
                                cmd.Parameters.AddWithValue(
                                    "@employee", employeeID);

                                cmd.Parameters.AddWithValue(
                                    "@start", start);

                                cmd.Parameters.AddWithValue(
                                    "@end", end);

                                cmd.Parameters.AddWithValue(
                                    "@hours", hours);

                                cmd.Parameters.AddWithValue(
                                    "@overtime", overtime);

                                cmd.Parameters.AddWithValue(
                                    "@workAmount", workAmount);

                                cmd.Parameters.AddWithValue(
                                    "@PositionSalary", positionSalary);

                                cmd.Parameters.AddWithValue(
                                    "@timeSalary", timeSalary);

                                cmd.Parameters.AddWithValue(
                                    "@pieceSalary", pieceSalary);

                                cmd.Parameters.AddWithValue(
                                    "@bonus", bonus);

                                cmd.Parameters.AddWithValue(
                                    "@total", totalSalary);

                                cmd.Parameters.AddWithValue(
                                    "@user", userID);

                                cmd.Parameters.AddWithValue(
                                    "@plannedHours", plannedHours);

                                cmd.Parameters.AddWithValue(
                                    "@completion", completion);

                                cmd.Parameters.AddWithValue(
                                    "@premium", premiumPercent);

                                cmd.Parameters.AddWithValue(
                                    "@advance", advanceAmount);

                                cmd.Parameters.AddWithValue(
                                    "@tax", taxAmount);

                                cmd.Parameters.AddWithValue(
                                    "@net", netSalary);

                                cmd.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();

                        // после этого всё переходит в утверждение к Глав Бух.
                        MessageBox.Show(
                            "Расчёт завершён. Ведомости отправлены на проверку.");
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }

                LoadPayroll();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка при расчёте зарплаты: " + ex.Message);
            }
        }


        // экспорты/импорты в трех форматах (xlsx, docx, pdf) для аванса, ЗП, общего по ЗП.
        private void ExportPayrollExcel(DataTable dt, DateTime startDate, DateTime endDate)
        {
            if (dt == null || dt.Rows.Count == 0)
            {
                MessageBox.Show("Нет данных для формирования отчёта.");
                return;
            }

            SaveFileDialog saveDialog = new SaveFileDialog
            {
                Filter = "Excel файл (*.xlsx)|*.xlsx",
                FileName = "Расчётная_ведомость_" +
                           startDate.ToString("yyyy_MM") + ".xlsx"
            };

            if (saveDialog.ShowDialog() != DialogResult.OK)
                return;

            // Получаем логин пользователя, который формирует отчёт, чтобы вставить в документ
            string reportUser = "";

            using (SqlConnection con = DB.GetConnection())
            using (SqlCommand cmd = new SqlCommand(
                "SELECT Login FROM Users WHERE UserID = @userID", con))
            {
                cmd.Parameters.Add("@userID", SqlDbType.Int).Value = userID;

                con.Open();

                object result = cmd.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                    reportUser = result.ToString();
            }

            using (XLWorkbook workbook = new XLWorkbook())
            {
                var ws = workbook.Worksheets.Add("Расчётная ведомость");

                int lastColumn = dt.Columns.Count;
                string lastColumnLetter =
                    XLHelper.GetColumnLetterFromNumber(lastColumn);

                // Заголовок
                ws.Cell("A1").Value =
                    "РАСЧЁТНАЯ ВЕДОМОСТЬ ПО ЗАРАБОТНОЙ ПЛАТЕ";

                ws.Range("A1:" + lastColumnLetter + "1").Merge();

                ws.Cell("A1").Style.Font.Bold = true;
                ws.Cell("A1").Style.Font.FontSize = 16;

                ws.Cell("A1").Style.Alignment.Horizontal =
                    XLAlignmentHorizontalValues.Center;

                // Информация об отчёте для документа
                ws.Cell("A2").Value = "Период:";
                ws.Cell("B2").Value =
                    startDate.ToString("dd.MM.yyyy") + " — " +
                    endDate.ToString("dd.MM.yyyy");

                ws.Cell("A3").Value = "Дата формирования:";
                ws.Cell("B3").Value = DateTime.Now.ToString("dd.MM.yyyy HH:mm");

                ws.Cell("A4").Value = "Сформировал:";
                ws.Cell("B4").Value = reportUser;

                ws.Cell("D4").Value = "Роль:";
                ws.Cell("E4").Value = userRole;

                // Таблица данных для документа
                ws.Cell("A5").InsertTable(dt);

                // Оформление заголовков таблицы
                ws.Range(5, 1, 5, lastColumn).Style.Font.Bold = true;

                ws.Range(5, 1, 5, lastColumn).Style.Fill.BackgroundColor =
                    XLColor.LightGray;

                ws.Range(5, 1, 5, lastColumn).Style.Alignment.Horizontal =
                    XLAlignmentHorizontalValues.Center;

                // Итоговая строка
                int totalRow = dt.Rows.Count + 6;

                ws.Cell(totalRow, 1).Value = "ИТОГО";

                // Суммируем числовые столбцы, кроме номера строки
                for (int col = 1; col <= dt.Columns.Count; col++)
                {
                    if (col == 1)
                        continue;

                    if (dt.Columns[col - 1].DataType == typeof(int) ||
                        dt.Columns[col - 1].DataType == typeof(decimal) ||
                        dt.Columns[col - 1].DataType == typeof(double) ||
                        dt.Columns[col - 1].DataType == typeof(float) ||
                        dt.Columns[col - 1].DataType == typeof(long))
                    {
                        string columnLetter =
                            XLHelper.GetColumnLetterFromNumber(col);

                        ws.Cell(totalRow, col).FormulaA1 =
                            "SUM(" + columnLetter + "6:" +
                            columnLetter + (totalRow - 1) + ")";
                    }
                }

                // Форматирование итоговой строки
                ws.Row(totalRow).Style.Font.Bold = true;

                ws.Row(totalRow).Style.Fill.BackgroundColor =
                    XLColor.LightGray;

                // Денежный формат
                for (int col = 1; col <= dt.Columns.Count; col++)
                {
                    string columnName = dt.Columns[col - 1].ColumnName;

                    if (columnName.Contains("Сумма") ||
                        columnName.Contains("Оклад") ||
                        columnName.Contains("часть") ||
                        columnName.Contains("Начислено") ||
                        columnName.Contains("Премия") ||
                        columnName.Contains("НДФЛ") ||
                        columnName.Contains("Аванс") ||
                        columnName.Contains("выплате"))
                    {
                        ws.Column(col).Style.NumberFormat.Format =
                            "#,##0.00";
                    }
                }

                // Формат часов и выработки
                for (int col = 1; col <= dt.Columns.Count; col++)
                {
                    string columnName = dt.Columns[col - 1].ColumnName;

                    if (columnName == "Часы" ||
                        columnName == "Сверхурочные" ||
                        columnName == "Выработка")
                    {
                        ws.Column(col).Style.NumberFormat.Format =
                            "#,##0.00";
                    }
                }

                // Границы таблицы
                ws.Range(5, 1, totalRow, lastColumn)
                    .Style.Border.OutsideBorder =
                    XLBorderStyleValues.Thin;

                ws.Range(5, 1, totalRow, lastColumn)
                    .Style.Border.InsideBorder =
                    XLBorderStyleValues.Thin;

                // Выравнивание и ширина столбцов
                ws.Columns().AdjustToContents();

                // Подписи
                int signatureRow = totalRow + 3;

                ws.Cell(signatureRow, 1).Value =
                    "Бухгалтер: ____________________";

                ws.Cell(signatureRow + 2, 1).Value =
                    "Главный бухгалтер: ____________________";

                ws.Cell(signatureRow + 4, 1).Value =
                    "Дата: ____________________";

                workbook.SaveAs(saveDialog.FileName);
            }

            MessageBox.Show("Excel-отчёт успешно сформирован.");
        }



        private void btnImportPdf_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "PDF файлы (*.pdf)|*.pdf";
                ofd.Title = "Выберите расчётную ведомость PDF";

                if (ofd.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    DateTime periodStart;
                    DateTime periodEnd;

                    DataTable importedData = ReadPdfFile(
                        ofd.FileName,
                        out periodStart,
                        out periodEnd);

                    string message =
                        "PDF успешно прочитан.\n\n" +
                        "Период: " +
                        periodStart.ToString("dd.MM.yyyy") +
                        " — " +
                        periodEnd.ToString("dd.MM.yyyy") +
                        "\nКоличество сотрудников: " +
                        importedData.Rows.Count +
                        "\n\nИмпортировать данные в базу данных?";

                    DialogResult result = MessageBox.Show(
                        message,
                        "Импорт PDF",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        ImportPayrollData(
                            importedData,
                            periodStart,
                            periodEnd);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Ошибка импорта PDF:\n" + ex.Message,
                        "Ошибка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }



        private bool IsPeriodApproved(
    DateTime startDate,
    DateTime endDate)
        {
            using (SqlConnection con = DB.GetConnection())
            {
                string query = @"
            SELECT
                COUNT(*),
                SUM(CASE
                    WHEN Status <> N'Утверждено'
                    THEN 1 ELSE 0
                END)
            FROM Payroll
            WHERE PeriodStart = @start
              AND PeriodEnd = @end";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@start", SqlDbType.Date).Value =
                        startDate.Date;

                    cmd.Parameters.Add("@end", SqlDbType.Date).Value =
                        endDate.Date;

                    con.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int total = Convert.ToInt32(reader[0]);

                            int notApproved = reader.IsDBNull(1)
                                ? 0
                                : Convert.ToInt32(reader[1]);

                            return total > 0 && notApproved == 0;
                        }
                    }
                }
            }

            return false;
        }

        private void btnReportExcel_Click(object sender, EventArgs e)
        {
            DateTime startDate = dtpPeriodStart.Value.Date;
            DateTime endDate = dtpPeriodEnd.Value.Date;

            if (startDate > endDate)
            {
                MessageBox.Show("Некорректный период.");
                return;
            }

            // Главный бухгалтер должен иметь полностью
            // утверждённую ведомость за выбранный период
            if (userRole == "Главный бухгалтер")
            {
                if (!IsPeriodApproved(startDate, endDate))
                {
                    MessageBox.Show(
                        "В выбранном периоде есть неутверждённые ведомости.",
                        "Отчёт недоступен",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }
            }

            DataTable dt = LoadReportData(startDate, endDate);

            if (dt.Rows.Count == 0)
                return;

            ExportPayrollExcel(dt, startDate, endDate);
        }



        private DataTable ReadPdfFile(
            string filePath,
            out DateTime periodStart,
            out DateTime periodEnd)
        {
            periodStart = DateTime.MinValue;
            periodEnd = DateTime.MinValue;

            string pdfText = "";

            // 1. Извлекаем текст из PDF
            using (UglyToad.PdfPig.PdfDocument pdf =
                UglyToad.PdfPig.PdfDocument.Open(filePath))
            {
                StringBuilder textBuilder = new StringBuilder();

                foreach (var page in pdf.GetPages())
                {
                    textBuilder.AppendLine(page.Text);
                }

                pdfText = textBuilder.ToString();
            }

            // 2. Определяем период
            Match periodMatch = Regex.Match(
                pdfText,
                @"Период:\s*(\d{2}\.\d{2}\.\d{4})\s*[—–-]\s*(\d{2}\.\d{2}\.\d{4})");

            if (!periodMatch.Success)
                throw new Exception("В PDF не найден период отчёта.");

            if (!TryParsePeriodText(
                periodMatch.Groups[1].Value + " — " +
                periodMatch.Groups[2].Value,
                out periodStart,
                out periodEnd))
            {
                throw new Exception("Не удалось распознать период PDF.");
            }

            // 3. Получаем сотрудников из базы
            HashSet<string> employeeNames = new HashSet<string>(
                StringComparer.OrdinalIgnoreCase);

            using (SqlConnection connection = DB.GetConnection())
            {
                connection.Open();

                string sql = @"
            SELECT
                LTRIM(RTRIM(
                    e.LastName + N' ' +
                    e.FirstName +
                    ISNULL(N' ' + NULLIF(e.MiddleName, N''), N'')
                ))
            FROM Employees e";

                using (SqlCommand command = new SqlCommand(sql, connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        employeeNames.Add(
                            NormalizePdfValue(reader.GetString(0)));
                    }
                }
            }

            // 4. Создаём таблицу результата
            DataTable dt = new DataTable();

            string[] headers =
            {
        "№",
        "Сотрудник",
        "Должность",
        "Форма оплаты",
        "Часы",
        "Сверхурочные",
        "Выработка",
        "Сумма работ",
        "Повременная часть",
        "Сдельная часть",
        "Начислено",
        "Премия",
        "НДФЛ",
        "Аванс",
        "К выплате",
        "Статус"
    };

            foreach (string header in headers)
                dt.Columns.Add(header);

            // 5. Разбиваем текст на непустые строки
            List<string> lines = pdfText
                .Split(new[] { '\r', '\n' },
                    StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .ToList();

            // Находим конец заголовков таблицы


            // Находим конец заголовков таблицы
            int statusHeaderIndex = lines.FindIndex(
                x => NormalizePdfValue(x).IndexOf(
                    "Статус",
                    StringComparison.OrdinalIgnoreCase) >= 0);

            if (statusHeaderIndex < 0)
            {
                throw new Exception(
                    "В PDF не найден заголовок «Статус». " +
                    "Проверьте структуру таблицы.");
            }

            // После заголовка идут данные сотрудников
            int index = statusHeaderIndex + 1;


            while (index < lines.Count)
            {
                string current = lines[index];

                if (NormalizePdfValue(current).StartsWith(
                    "ИТОГО",
                    StringComparison.OrdinalIgnoreCase))
                {
                    break;
                }

                // Ищем номер строки
                if (!int.TryParse(current, out int number))
                {
                    index++;
                    continue;
                }

                index++;

                // Собираем ФИО из одной или нескольких строк
                string employeeName = null;
                int nameLineCount = 0;
                string nameCandidate = "";

                for (int i = 1; i <= 5 && index + i - 1 < lines.Count; i++)
                {
                    string part = lines[index + i - 1];

                    if (NormalizePdfValue(part).StartsWith(
                        "ИТОГО",
                        StringComparison.OrdinalIgnoreCase))
                        break;

                    nameCandidate = string.IsNullOrEmpty(nameCandidate)
                        ? part
                        : nameCandidate + " " + part;

                    string normalizedName = NormalizePdfValue(nameCandidate);

                    if (employeeNames.Contains(normalizedName))
                    {
                        employeeName = normalizedName;
                        nameLineCount = i;
                        break;
                    }
                }

                if (employeeName == null)
                {
                    throw new Exception(
                        "Не удалось определить сотрудника около строки № " +
                        number + ". Проверьте ФИО в PDF и базе данных.");
                }

                index += nameLineCount;

                // После ФИО должны идти 14 полей
                if (index + 14 > lines.Count)
                    throw new Exception(
                        "В PDF обнаружена неполная строка сотрудника № " +
                        number + ".");

                DataRow row = dt.NewRow();

                row["№"] = number;
                row["Сотрудник"] = employeeName;

                string[] remainingHeaders =
                {
            "Должность",
            "Форма оплаты",
            "Часы",
            "Сверхурочные",
            "Выработка",
            "Сумма работ",
            "Повременная часть",
            "Сдельная часть",
            "Начислено",
            "Премия",
            "НДФЛ",
            "Аванс",
            "К выплате",
            "Статус"
        };

                foreach (string header in remainingHeaders)
                {
                    row[header] = lines[index].Trim();
                    index++;
                }

                dt.Rows.Add(row);
            }

            if (dt.Rows.Count == 0)
                throw new Exception("В PDF не найдены строки сотрудников.");

            return dt;
        }

        private string NormalizePdfValue(string value)
        {
            return Regex.Replace(
                value ?? "",
                @"\s+",
                " ").Trim();
        }

        private void btnReportPdf_Click(object sender, EventArgs e)
        {
            DateTime startDate = dtpPeriodStart.Value.Date;
            DateTime endDate = dtpPeriodEnd.Value.Date;

            if (startDate > endDate)
            {
                MessageBox.Show("Неверно указан период.");
                return;
            }

            // Проверяем права пользователя
            if (userRole != "Бухгалтер" &&
                userRole != "Главный бухгалтер")
            {
                MessageBox.Show("Нет прав на формирование отчёта.");
                return;
            }

            // Главный бухгалтер формирует отчёт
            // только по полностью утверждённому периоду
            if (userRole == "Главный бухгалтер")
            {
                if (!IsPeriodApproved(startDate, endDate))
                {
                    MessageBox.Show(
                        "В выбранном периоде есть неутверждённые ведомости.",
                        "Отчёт недоступен",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }
            }

            // Получаем данные отчёта
            DataTable dt = LoadReportData(startDate, endDate);

            if (dt == null || dt.Rows.Count == 0)
                return;

            // Получаем логин пользователя
            string reportUser = "";

            using (SqlConnection con = DB.GetConnection())
            using (SqlCommand cmd = new SqlCommand(
                "SELECT Login FROM Users WHERE UserID = @userID", con))
            {
                cmd.Parameters.Add("@userID", SqlDbType.Int).Value = userID;

                con.Open();

                object result = cmd.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                    reportUser = result.ToString();
            }

            SaveFileDialog dialog = new SaveFileDialog
            {
                Filter = "PDF файл (*.pdf)|*.pdf",
                FileName = "Расчётная_ведомость_" +
                          startDate.ToString("yyyy_MM") + ".pdf"
            };

            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            MigraDoc.PredefinedFontsAndChars.ErrorFontName = "Arial";

            // Создаём PDF-документ
            MigraDoc.DocumentObjectModel.Document document =
                new MigraDoc.DocumentObjectModel.Document();

            document.Info.Title = "Расчётная ведомость по заработной плате";

            MigraDoc.DocumentObjectModel.Section section =
                document.AddSection();

            // Настройки страницы
            section.PageSetup.Orientation =
                MigraDoc.DocumentObjectModel.Orientation.Landscape;

            section.PageSetup.TopMargin =
                MigraDoc.DocumentObjectModel.Unit.FromCentimeter(1.5);

            section.PageSetup.BottomMargin =
                MigraDoc.DocumentObjectModel.Unit.FromCentimeter(1.5);

            section.PageSetup.LeftMargin =
                MigraDoc.DocumentObjectModel.Unit.FromCentimeter(1);

            section.PageSetup.RightMargin =
                MigraDoc.DocumentObjectModel.Unit.FromCentimeter(1);

            // Заголовок
            MigraDoc.DocumentObjectModel.Paragraph title =
                 section.AddParagraph(
                     "РАСЧЁТНАЯ\u00A0\u00A0ВЕДОМОСТЬ\u00A0\u00A0ПО\u00A0\u00A0ЗАРАБОТНОЙ\u00A0\u00A0ПЛАТЕ");

            title.Format.Font.Name = "Arial";
            title.Format.Font.Size = 14;
            title.Format.Font.Bold = true;

            title.Format.Alignment =
                MigraDoc.DocumentObjectModel.ParagraphAlignment.Center;

            section.AddParagraph(
                "Период: " + startDate.ToString("dd.MM.yyyy") +
                " — " + endDate.ToString("dd.MM.yyyy"));

            section.AddParagraph(
                "Дата формирования: " +
                DateTime.Now.ToString("dd.MM.yyyy HH:mm"));

            section.AddParagraph(
                "Сформировал: " + reportUser);

            section.AddParagraph(
                "Роль: " + userRole);

            section.AddParagraph("");

            // Создаём таблицу
            MigraDoc.DocumentObjectModel.Tables.Table table =
                section.AddTable();

            table.Borders.Width = 0.5;
            table.Rows.LeftIndent = 0;

            // Ширина столбцов
            double columnWidth = 25.0 / dt.Columns.Count;

            for (int i = 0; i < dt.Columns.Count; i++)
            {
                MigraDoc.DocumentObjectModel.Tables.Column column =
                    table.AddColumn(
                        MigraDoc.DocumentObjectModel.Unit.FromCentimeter(
                            columnWidth));

                column.Format.Alignment =
                    MigraDoc.DocumentObjectModel.ParagraphAlignment.Center;
            }

            // Заголовок таблицы
            MigraDoc.DocumentObjectModel.Tables.Row header =
                table.AddRow();

            header.HeadingFormat = true;

            header.Shading.Color =
                MigraDoc.DocumentObjectModel.Colors.LightGray;

            header.Format.Font.Bold = true;
            header.Format.Font.Size = 6;

            for (int i = 0; i < dt.Columns.Count; i++)
            {
                header.Cells[i].AddParagraph(
                    dt.Columns[i].ColumnName);

                header.Cells[i].Format.Font.Bold = true;
                header.Cells[i].Format.Font.Size = 6;
            }

            // Строки данных
            foreach (DataRow dataRow in dt.Rows)
            {
                MigraDoc.DocumentObjectModel.Tables.Row row =
                    table.AddRow();

                row.Format.Font.Size = 6;

                for (int i = 0; i < dt.Columns.Count; i++)
                {
                    string value = "";

                    if (dataRow[i] != DBNull.Value)
                    {
                        if (dt.Columns[i].DataType == typeof(DateTime))
                        {
                            value = Convert.ToDateTime(dataRow[i])
                                .ToString("dd.MM.yyyy");
                        }
                        else if (dt.Columns[i].DataType == typeof(decimal) ||
                                 dt.Columns[i].DataType == typeof(double) ||
                                 dt.Columns[i].DataType == typeof(float))
                        {
                            value = Convert.ToDecimal(dataRow[i])
                                .ToString("N2");
                        }
                        else
                        {
                            value = Convert.ToString(dataRow[i]);
                        }
                    }

                    row.Cells[i].AddParagraph(value);
                }
            }

            // Итоговая строка
            MigraDoc.DocumentObjectModel.Tables.Row totalRow =
                table.AddRow();

            totalRow.Format.Font.Bold = true;
            totalRow.Format.Font.Size = 6;

            totalRow.Shading.Color =
                MigraDoc.DocumentObjectModel.Colors.LightGray;

            totalRow.Cells[0].AddParagraph("ИТОГО");

            // Суммируем денежные показатели
            for (int i = 1; i < dt.Columns.Count; i++)
            {
                string columnName = dt.Columns[i].ColumnName;

                bool isMoneyColumn =
                     columnName == "Сумма работ" ||
                     columnName == "Оклад" ||
                     columnName == "Повременная часть" ||
                     columnName == "Сдельная часть" ||
                     columnName == "Начислено" ||
                     columnName == "Премия" ||
                     columnName == "НДФЛ" ||
                     columnName == "Аванс" ||
                     columnName == "К выплате";

                if (isMoneyColumn)
                {
                    decimal sum = 0;

                    foreach (DataRow dataRow in dt.Rows)
                    {
                        if (dataRow[i] != DBNull.Value)
                            sum += Convert.ToDecimal(dataRow[i]);
                    }

                    totalRow.Cells[i].AddParagraph(sum.ToString("N2"));
                }
                else
                {
                    totalRow.Cells[i].AddParagraph("");
                }
            }

            // Подписи
            section.AddParagraph("");
            section.AddParagraph("Бухгалтер: __________________________");
            section.AddParagraph("");
            section.AddParagraph("Главный бухгалтер: __________________________");
            section.AddParagraph("");
            section.AddParagraph("Дата: __________________________");

            // Создаём PDF
            MigraDoc.Rendering.PdfDocumentRenderer renderer =
                new MigraDoc.Rendering.PdfDocumentRenderer();

            renderer.Document = document;
            renderer.RenderDocument();

            renderer.PdfDocument.Save(dialog.FileName);

            MessageBox.Show("PDF-отчёт успешно сформирован.");
        }


        private DataTable LoadReportData(
    DateTime startDate,
    DateTime endDate)
        {
            DataTable dt = new DataTable();

            if (userRole != "Бухгалтер" &&
                userRole != "Главный бухгалтер")
            {
                MessageBox.Show("Нет прав на формирование отчёта.");
                return dt;
            }

            string requiredStatus = userRole == "Главный бухгалтер"
                ? "Утверждено"
                : "На проверке";

            string payoutColumn = userRole == "Главный бухгалтер"
                ? "p.NetSalary AS [К выплате],"
                : "";

            string query = @"
        SELECT
            ROW_NUMBER() OVER (
                ORDER BY e.LastName, e.FirstName
            ) AS [№],

            e.LastName + N' ' + e.FirstName +
                ISNULL(N' ' + e.MiddleName, N'')
                AS [Сотрудник],

            pos.PositionName AS [Должность],
            pt.PaymentTypeName AS [Форма оплаты],

            p.HoursWorked AS [Часы],
            p.OvertimeHours AS [Сверхурочные],

            ISNULL(w.ActualQuantity, 0) AS [Выработка],

            p.WorkAmount AS [Сумма работ],
            p.PositionSalary AS [Оклад],
            p.TimeSalary AS [Повременная часть],
            p.PieceSalary AS [Сдельная часть],
            p.TotalSalary AS [Начислено],
            p.Bonus AS [Премия],
            p.TaxAmount AS [НДФЛ],
            p.AdvanceAmount AS [Аванс],

            " + payoutColumn + @"

            p.Status AS [Статус]

        FROM Payroll p

        INNER JOIN Employees e
            ON p.EmployeeID = e.EmployeeID

        LEFT JOIN Positions pos
            ON e.PositionID = pos.PositionID

        LEFT JOIN PaymentTypes pt
            ON e.PaymentTypeID = pt.PaymentTypeID


        OUTER APPLY
        (
            SELECT SUM(wr.Quantity) AS ActualQuantity
            FROM WorkRecords wr
            WHERE wr.EmployeeID = p.EmployeeID
              AND wr.WorkDate >= p.PeriodStart
              AND wr.WorkDate < DATEADD(
                  DAY, 1, p.PeriodEnd
              )
        ) w

        WHERE p.PeriodStart = @start
          AND p.PeriodEnd = @end
          AND p.Status = @status

        ORDER BY e.LastName, e.FirstName";

            using (SqlConnection con = DB.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.Add("@start", SqlDbType.Date).Value =
                    startDate.Date;

                cmd.Parameters.Add("@end", SqlDbType.Date).Value =
                    endDate.Date;

                cmd.Parameters.Add("@status", SqlDbType.NVarChar, 50).Value =
                    requiredStatus;

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }

            if (dt.Rows.Count == 0)
            {
                MessageBox.Show(
                    userRole == "Главный бухгалтер"
                        ? "За выбранный период нет утверждённых ведомостей."
                        : "За выбранный период нет ведомостей на проверке.");

                return dt;
            }

            return dt;
        }


        private void btnReportWord_Click(object sender, EventArgs e)
        {
            DateTime startDate = dtpPeriodStart.Value.Date;
            DateTime endDate = dtpPeriodEnd.Value.Date;

            if (startDate > endDate)
            {
                MessageBox.Show("Неверно указан период.");
                return;
            }

            if (userRole != "Бухгалтер" &&
                userRole != "Главный бухгалтер")
            {
                MessageBox.Show("Нет прав на формирование отчёта.");
                return;
            }

            // Главный бухгалтер формирует отчёт
            // только по полностью утверждённому периоду
            if (userRole == "Главный бухгалтер")
            {
                if (!IsPeriodApproved(startDate, endDate))
                {
                    MessageBox.Show(
                        "В выбранном периоде есть неутверждённые ведомости.",
                        "Отчёт недоступен",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }
            }

            DataTable dt = LoadReportData(startDate, endDate);

            if (dt == null || dt.Rows.Count == 0)
                return;

            SaveFileDialog dialog = new SaveFileDialog
            {
                Filter = "Документ Word (*.docx)|*.docx",
                FileName = "Расчётная_ведомость_" +
                           startDate.ToString("yyyy_MM") + ".docx"
            };

            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                using (DocumentFormat.OpenXml.Packaging.WordprocessingDocument wordDocument =
                    DocumentFormat.OpenXml.Packaging.WordprocessingDocument.Create(
                        dialog.FileName,
                        DocumentFormat.OpenXml.WordprocessingDocumentType.Document))
                {
                    var mainPart = wordDocument.AddMainDocumentPart();
                    mainPart.Document = new DocumentFormat.OpenXml.Wordprocessing.Document();

                    var body = mainPart.Document.AppendChild(
                        new DocumentFormat.OpenXml.Wordprocessing.Body());

                    // Заголовок
                    var title = new DocumentFormat.OpenXml.Wordprocessing.Paragraph(
                        new DocumentFormat.OpenXml.Wordprocessing.Run(
                            new DocumentFormat.OpenXml.Wordprocessing.Text(
                                "РАСЧЁТНАЯ ВЕДОМОСТЬ ПО ЗАРАБОТНОЙ ПЛАТЕ")));

                    title.ParagraphProperties =
                        new DocumentFormat.OpenXml.Wordprocessing.ParagraphProperties(
                            new DocumentFormat.OpenXml.Wordprocessing.Justification
                            {
                                Val = DocumentFormat.OpenXml.Wordprocessing.JustificationValues.Center
                            });

                    title.ParagraphProperties.Append(
                        new DocumentFormat.OpenXml.Wordprocessing.ParagraphMarkRunProperties(
                            new DocumentFormat.OpenXml.Wordprocessing.RunFonts
                            {
                                Ascii = "Arial",
                                HighAnsi = "Arial"
                            }));

                    body.Append(title);

                    body.Append(new DocumentFormat.OpenXml.Wordprocessing.Paragraph(
                        new DocumentFormat.OpenXml.Wordprocessing.Run(
                            new DocumentFormat.OpenXml.Wordprocessing.Text(
                                "Период: " + startDate.ToString("dd.MM.yyyy") +
                                " — " + endDate.ToString("dd.MM.yyyy")))));

                    body.Append(new DocumentFormat.OpenXml.Wordprocessing.Paragraph(
                        new DocumentFormat.OpenXml.Wordprocessing.Run(
                            new DocumentFormat.OpenXml.Wordprocessing.Text(
                                "Дата формирования: " +
                                DateTime.Now.ToString("dd.MM.yyyy HH:mm")))));

                    body.Append(new DocumentFormat.OpenXml.Wordprocessing.Paragraph(
                        new DocumentFormat.OpenXml.Wordprocessing.Run(
                            new DocumentFormat.OpenXml.Wordprocessing.Text(
                                "Роль: " + userRole))));

                    // Таблица
                    var wordTable = new DocumentFormat.OpenXml.Wordprocessing.Table();

                    var tableProperties =
                        new DocumentFormat.OpenXml.Wordprocessing.TableProperties(
                            new DocumentFormat.OpenXml.Wordprocessing.TableBorders(
                                new DocumentFormat.OpenXml.Wordprocessing.TopBorder
                                {
                                    Val = DocumentFormat.OpenXml.Wordprocessing.BorderValues.Single,
                                    Size = 4
                                },
                                new DocumentFormat.OpenXml.Wordprocessing.BottomBorder
                                {
                                    Val = DocumentFormat.OpenXml.Wordprocessing.BorderValues.Single,
                                    Size = 4
                                },
                                new DocumentFormat.OpenXml.Wordprocessing.LeftBorder
                                {
                                    Val = DocumentFormat.OpenXml.Wordprocessing.BorderValues.Single,
                                    Size = 4
                                },
                                new DocumentFormat.OpenXml.Wordprocessing.RightBorder
                                {
                                    Val = DocumentFormat.OpenXml.Wordprocessing.BorderValues.Single,
                                    Size = 4
                                },
                                new DocumentFormat.OpenXml.Wordprocessing.InsideHorizontalBorder
                                {
                                    Val = DocumentFormat.OpenXml.Wordprocessing.BorderValues.Single,
                                    Size = 4
                                },
                                new DocumentFormat.OpenXml.Wordprocessing.InsideVerticalBorder
                                {
                                    Val = DocumentFormat.OpenXml.Wordprocessing.BorderValues.Single,
                                    Size = 4
                                }));

                    // Таблица занимает всю ширину страницы
                    tableProperties.Append(
                        new DocumentFormat.OpenXml.Wordprocessing.TableWidth
                        {
                            Width = "5000",
                            Type = DocumentFormat.OpenXml.Wordprocessing.TableWidthUnitValues.Pct
                        });

                    // Автоматическая подгонка ширины столбцов
                    tableProperties.Append(
                        new DocumentFormat.OpenXml.Wordprocessing.TableLayout
                        {
                            Type = DocumentFormat.OpenXml.Wordprocessing.TableLayoutValues.Autofit
                        });

                    wordTable.AppendChild(tableProperties);

                    // Заголовки столбцов
                    var headerRow =
                        new DocumentFormat.OpenXml.Wordprocessing.TableRow();

                    foreach (DataColumn column in dt.Columns)
                    {
                        var cell = new DocumentFormat.OpenXml.Wordprocessing.TableCell();

                        cell.Append(new DocumentFormat.OpenXml.Wordprocessing.Paragraph(
                            new DocumentFormat.OpenXml.Wordprocessing.Run(
                                new DocumentFormat.OpenXml.Wordprocessing.Text(
                                    column.ColumnName))));

                        headerRow.Append(cell);
                    }

                    wordTable.Append(headerRow);

                    // Данные
                    foreach (DataRow dataRow in dt.Rows)
                    {
                        var row =
                            new DocumentFormat.OpenXml.Wordprocessing.TableRow();

                        foreach (DataColumn column in dt.Columns)
                        {
                            string value = "";

                            if (dataRow[column] != DBNull.Value)
                            {
                                if (column.DataType == typeof(decimal) ||
                                    column.DataType == typeof(double) ||
                                    column.DataType == typeof(float))
                                {
                                    value = Convert.ToDecimal(dataRow[column]).ToString("N2");
                                }
                                else
                                {
                                    value = Convert.ToString(dataRow[column]);
                                }
                            }

                            var cell =
                                new DocumentFormat.OpenXml.Wordprocessing.TableCell();

                            cell.Append(
                                new DocumentFormat.OpenXml.Wordprocessing.Paragraph(
                                    new DocumentFormat.OpenXml.Wordprocessing.Run(
                                        new DocumentFormat.OpenXml.Wordprocessing.Text(value))));

                            row.Append(cell);
                        }

                        wordTable.Append(row);
                    }

                    // Итоги
                    var totalRow =
                        new DocumentFormat.OpenXml.Wordprocessing.TableRow();

                    for (int i = 0; i < dt.Columns.Count; i++)
                    {
                        string value = "";

                        string columnName = dt.Columns[i].ColumnName;

                        bool isMoneyColumn =
                            columnName == "Сумма работ" ||
                            columnName == "Оклад" ||
                            columnName == "Повременная часть" ||
                            columnName == "Сдельная часть" ||
                            columnName == "Начислено" ||
                            columnName == "Премия" ||
                            columnName == "НДФЛ" ||
                            columnName == "Аванс" ||
                            columnName == "К выплате";

                        if (i == 0)
                        {
                            value = "ИТОГО";
                        }
                        else if (isMoneyColumn)
                        {
                            decimal sum = 0;

                            foreach (DataRow dataRow in dt.Rows)
                            {
                                if (dataRow[i] != DBNull.Value)
                                    sum += Convert.ToDecimal(dataRow[i]);
                            }

                            value = sum.ToString("N2");
                        }

                        var cell =
                            new DocumentFormat.OpenXml.Wordprocessing.TableCell();

                        cell.Append(
                            new DocumentFormat.OpenXml.Wordprocessing.Paragraph(
                                new DocumentFormat.OpenXml.Wordprocessing.Run(
                                    new DocumentFormat.OpenXml.Wordprocessing.Text(value))));

                        totalRow.Append(cell);
                    }

                    wordTable.Append(totalRow);
                    // Уменьшаем шрифт внутри таблицы
                    foreach (var run in wordTable.Descendants<
                        DocumentFormat.OpenXml.Wordprocessing.Run>())
                    {
                        if (run.RunProperties == null)
                        {
                            run.RunProperties =
                                new DocumentFormat.OpenXml.Wordprocessing.RunProperties();
                        }

                        run.RunProperties.FontSize =
                            new DocumentFormat.OpenXml.Wordprocessing.FontSize
                            {
                                Val = "14" // 7 пунктов
                            };

                        run.RunProperties.RunFonts =
                            new DocumentFormat.OpenXml.Wordprocessing.RunFonts
                            {
                                Ascii = "Arial",
                                HighAnsi = "Arial"
                            };
                    }

                    body.Append(wordTable);

                    // Подписи
                    body.Append(new DocumentFormat.OpenXml.Wordprocessing.Paragraph(
                        new DocumentFormat.OpenXml.Wordprocessing.Run(
                            new DocumentFormat.OpenXml.Wordprocessing.Text(
                                "Бухгалтер: ______________________________"))));

                    body.Append(new DocumentFormat.OpenXml.Wordprocessing.Paragraph(
                        new DocumentFormat.OpenXml.Wordprocessing.Run(
                            new DocumentFormat.OpenXml.Wordprocessing.Text(
                                "Главный бухгалтер: ______________________________"))));

                    body.Append(new DocumentFormat.OpenXml.Wordprocessing.Paragraph(
                        new DocumentFormat.OpenXml.Wordprocessing.Run(
                            new DocumentFormat.OpenXml.Wordprocessing.Text(
                                "Дата: ______________________________"))));

                    // Настройки страницы A4 — альбомная ориентация
                    var sectionProperties =
                        new DocumentFormat.OpenXml.Wordprocessing.SectionProperties();

                    sectionProperties.Append(
                        new DocumentFormat.OpenXml.Wordprocessing.PageSize
                        {
                            Width = 16838U,
                            Height = 11906U,
                            Orient =
                                DocumentFormat.OpenXml.Wordprocessing.PageOrientationValues.Landscape
                        });

                    // Уменьшенные поля страницы
                    sectionProperties.Append(
                        new DocumentFormat.OpenXml.Wordprocessing.PageMargin
                        {
                            Top = 500,
                            Bottom = 500,
                            Left = 400,
                            Right = 400,
                            Header = 300,
                            Footer = 300
                        });

                    body.Append(sectionProperties);
                    mainPart.Document.Save();
                }

                MessageBox.Show("Word-отчёт успешно сформирован.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка при создании Word-отчёта: " + ex.Message);
            }
        }

        private void btnImportExcel_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Title = "Выберите Excel-файл ведомости";
                openFileDialog.Filter = "Excel файлы (*.xlsx)|*.xlsx";

                if (openFileDialog.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    DataTable importedData =
                        ReadExcelFile(openFileDialog.FileName);

                    DateTime periodStart;
                    DateTime periodEnd;

                    if (!TryReadExcelPeriod(
                        openFileDialog.FileName,
                        out periodStart,
                        out periodEnd))
                    {
                        MessageBox.Show(
                            "Не удалось определить период ведомости. " +
                            "Проверьте содержимое ячейки B2.",
                            "Импорт",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

                        return;
                    }

                    if (importedData.Rows.Count == 0)
                    {
                        MessageBox.Show(
                            "В файле не найдены строки с данными.",
                            "Импорт",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

                        return;
                    }

                    string message =
                        "Файл успешно прочитан.\n\n" +
                        "Количество строк: " + importedData.Rows.Count +
                        "\nКоличество столбцов: " + importedData.Columns.Count +
                        "\n\nНайденные столбцы:\n";

                    foreach (DataColumn column in importedData.Columns)
                    {
                        message += "• " + column.ColumnName + "\n";
                    }

                    message += "\nПериод: " +
                        periodStart.ToString("dd.MM.yyyy") +
                        " — " +
                        periodEnd.ToString("dd.MM.yyyy");

                    DialogResult result = MessageBox.Show(
     message + "\n\nИмпортировать данные в базу данных?",
     "Проверка Excel",
     MessageBoxButtons.YesNo,
     MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        ImportPayrollData(
                            importedData,
                            periodStart,
                            periodEnd);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Ошибка чтения Excel-файла:\n" + ex.Message,
                        "Ошибка импорта",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }


   


        private DataTable ReadWordFile(
    string filePath,
    out DateTime periodStart,
    out DateTime periodEnd)
        {
            periodStart = DateTime.MinValue;
            periodEnd = DateTime.MinValue;

            DataTable dt = new DataTable();

            using (WordprocessingDocument document =
                WordprocessingDocument.Open(filePath, false))
            {
                var body = document.MainDocumentPart.Document.Body;

                // Получаем период из текста документа
                foreach (var paragraph in body.Descendants<
                    DocumentFormat.OpenXml.Wordprocessing.Paragraph>())
                {
                    string text = paragraph.InnerText.Trim();

                    if (text.StartsWith(
                        "Период:",
                        StringComparison.OrdinalIgnoreCase))
                    {
                        if (!TryParsePeriodText(
                            text.Replace("Период:", "").Trim(),
                            out periodStart,
                            out periodEnd))
                        {
                            throw new Exception(
                                "Не удалось определить период Word-документа.");
                        }

                        break;
                    }
                }

                if (periodStart == DateTime.MinValue)
                    throw new Exception("В документе не найден период.");

                // Получаем таблицу отчёта
                var table = body.Descendants<
                    DocumentFormat.OpenXml.Wordprocessing.Table>()
                    .FirstOrDefault();

                if (table == null)
                    throw new Exception("В Word-документе не найдена таблица.");

                var rows = table.Elements<
                    DocumentFormat.OpenXml.Wordprocessing.TableRow>()
                    .ToList();

                if (rows.Count < 2)
                    throw new Exception("В таблице нет строк с данными.");

                // Первая строка — заголовки
                var headers = rows[0].Elements<
                    DocumentFormat.OpenXml.Wordprocessing.TableCell>()
                    .Select(c => c.InnerText.Trim())
                    .ToList();

                if (!headers.Contains("Сотрудник"))
                    throw new Exception(
                        "В таблице отсутствует столбец «Сотрудник».");

                foreach (string header in headers)
                {
                    if (string.IsNullOrWhiteSpace(header))
                        throw new Exception("В таблице есть пустой заголовок.");

                    if (dt.Columns.Contains(header))
                        throw new Exception(
                            "В таблице обнаружены повторяющиеся заголовки.");

                    dt.Columns.Add(header);
                }

                // Остальные строки — данные
                for (int i = 1; i < rows.Count; i++)
                {
                    var cells = rows[i].Elements<
                        DocumentFormat.OpenXml.Wordprocessing.TableCell>()
                        .ToList();

                    if (cells.Count == 0)
                        continue;

                    string firstCell = cells[0].InnerText.Trim();

                    // Итоговую строку не импортируем
                    if (firstCell.Equals(
                        "ИТОГО",
                        StringComparison.OrdinalIgnoreCase))
                        break;

                    if (cells.Count != headers.Count)
                        continue;

                    DataRow dataRow = dt.NewRow();
                    bool hasData = false;

                    for (int j = 0; j < headers.Count; j++)
                    {
                        string value = cells[j].InnerText.Trim();

                        if (!string.IsNullOrWhiteSpace(value))
                        {
                            dataRow[headers[j]] = value;
                            hasData = true;
                        }
                    }

                    if (hasData)
                        dt.Rows.Add(dataRow);
                }
            }

            return dt;
        }

        private bool TryParsePeriodText(
    string periodText,
    out DateTime periodStart,
    out DateTime periodEnd)
        {
            periodStart = DateTime.MinValue;
            periodEnd = DateTime.MinValue;

            string[] separators = { "—", "–", "-" };

            string[] parts = periodText.Split(
                separators,
                StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length != 2)
                return false;

            string format = "dd.MM.yyyy";

            if (!DateTime.TryParseExact(
                parts[0].Trim(),
                format,
                CultureInfo.GetCultureInfo("ru-RU"),
                DateTimeStyles.None,
                out periodStart))
                return false;

            if (!DateTime.TryParseExact(
                parts[1].Trim(),
                format,
                CultureInfo.GetCultureInfo("ru-RU"),
                DateTimeStyles.None,
                out periodEnd))
                return false;

            return periodEnd >= periodStart;
        }

        private void btnImportWord_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = "Выберите Word-отчёт";
                dialog.Filter = "Word файлы (*.docx)|*.docx";

                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    DateTime periodStart;
                    DateTime periodEnd;

                    DataTable importedData = ReadWordFile(
                        dialog.FileName,
                        out periodStart,
                        out periodEnd);

                    if (importedData.Rows.Count == 0)
                    {
                        MessageBox.Show("В документе нет строк с данными.");
                        return;
                    }

                    string message =
                        "Word-файл успешно прочитан.\n\n" +
                        "Количество строк: " + importedData.Rows.Count +
                        "\nПериод: " +
                        periodStart.ToString("dd.MM.yyyy") +
                        " — " +
                        periodEnd.ToString("dd.MM.yyyy") +
                        "\n\nНайденные столбцы:\n";

                    foreach (DataColumn column in importedData.Columns)
                    {
                        message += "• " + column.ColumnName + "\n";
                    }

                    DialogResult result = MessageBox.Show(
                        message + "\nИмпортировать данные в базу?",
                        "Проверка Word",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        ImportPayrollData(
                            importedData,
                            periodStart,
                            periodEnd);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Ошибка импорта Word:\n" + ex.Message,
                        "Ошибка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }



        private void ImportPayrollData(
    DataTable dt,
    DateTime periodStart,
    DateTime periodEnd)
        {
            Dictionary<string, string> fieldMap =
                new Dictionary<string, string>
            {
        { "HoursWorked", "Часы" },
        { "OvertimeHours", "Сверхурочные" },
        { "WorkAmount", "Сумма работ" },
        { "PositionSalary", "Оклад" },
        { "TimeSalary", "Повременная часть" },
        { "PieceSalary", "Сдельная часть" },
        { "TotalSalary", "Начислено" },
        { "Bonus", "Премия" },
        { "TaxAmount", "НДФЛ" },
        { "AdvanceAmount", "Аванс" },
        { "NetSalary", "К выплате" }
            };

            int inserted = 0;
            int updated = 0;
            int skipped = 0;

            using (SqlConnection con = DB.GetConnection())
            {
                con.Open();

                using (SqlTransaction transaction = con.BeginTransaction())
                {
                    try
                    {
                        foreach (DataRow row in dt.Rows)
                        {
                            string fullName = dt.Columns.Contains("Сотрудник")
                                ? row["Сотрудник"].ToString().Trim()
                                : "";

                            string position = dt.Columns.Contains("Должность")
                                ? row["Должность"].ToString().Trim()
                                : "";

                            if (string.IsNullOrWhiteSpace(fullName))
                            {
                                skipped++;
                                continue;
                            }

                            // Утверждённые строки из файла не импортируем
                            string importedStatus = dt.Columns.Contains("Статус")
                                ? row["Статус"].ToString().Trim()
                                : "";

                            if (importedStatus == "Утверждено")
                            {
                                skipped++;
                                continue;
                            }

                            // Ищем сотрудника по ФИО и должности
                            string employeeQuery = @"
                        SELECT e.EmployeeID
                        FROM Employees e
                        LEFT JOIN Positions pos
                            ON e.PositionID = pos.PositionID
                        WHERE LTRIM(RTRIM(
                            e.LastName + N' ' +
                            e.FirstName +
                            ISNULL(N' ' + NULLIF(e.MiddleName, N''), N'')
                        )) = @fullName
                        AND (@position = N''
                             OR pos.PositionName = @position)";

                            List<int> employeeIDs = new List<int>();

                            using (SqlCommand cmd = new SqlCommand(
                                employeeQuery, con, transaction))
                            {
                                cmd.Parameters.Add(
                                    "@fullName", SqlDbType.NVarChar, 300).Value =
                                    fullName;

                                cmd.Parameters.Add(
                                    "@position", SqlDbType.NVarChar, 200).Value =
                                    position;

                                using (SqlDataReader reader = cmd.ExecuteReader())
                                {
                                    while (reader.Read())
                                    {
                                        employeeIDs.Add(
                                            Convert.ToInt32(reader["EmployeeID"]));
                                    }
                                }
                            }

                            // Не импортируем неизвестных или неоднозначных сотрудников
                            if (employeeIDs.Count != 1)
                            {
                                skipped++;
                                continue;
                            }

                            int employeeID = employeeIDs[0];

                            // Собираем только заполненные числовые поля
                            Dictionary<string, decimal> values =
                                new Dictionary<string, decimal>();

                            bool invalidValue = false;

                            foreach (var field in fieldMap)
                            {
                                string columnName = field.Value;

                                if (!dt.Columns.Contains(columnName))
                                    continue;

                                string textValue =
                                    row[columnName].ToString().Trim();

                                // Пустые значения пропускаем
                                if (string.IsNullOrWhiteSpace(textValue))
                                    continue;

                                decimal number;

                                if (!TryParseImportDecimal(textValue, out number))
                                {
                                    invalidValue = true;
                                    break;
                                }

                                if (number < 0)
                                {
                                    invalidValue = true;
                                    break;
                                }

                                values[field.Key] = number;
                            }

                            if (invalidValue)
                            {
                                skipped++;
                                continue;
                            }

                            // Ищем ведомость за этот период
                            string payrollQuery = @"
                        SELECT PayrollID, Status
                        FROM Payroll
                        WHERE EmployeeID = @employee
                          AND PeriodStart = @start
                          AND PeriodEnd = @end";

                            int payrollID = 0;
                            string currentStatus = "";
                            int payrollCount = 0;

                            using (SqlCommand cmd = new SqlCommand(
                                payrollQuery, con, transaction))
                            {
                                cmd.Parameters.Add(
                                    "@employee", SqlDbType.Int).Value = employeeID;

                                cmd.Parameters.Add(
                                    "@start", SqlDbType.Date).Value =
                                    periodStart.Date;

                                cmd.Parameters.Add(
                                    "@end", SqlDbType.Date).Value =
                                    periodEnd.Date;

                                using (SqlDataReader reader = cmd.ExecuteReader())
                                {
                                    while (reader.Read())
                                    {
                                        payrollCount++;

                                        payrollID = Convert.ToInt32(
                                            reader["PayrollID"]);

                                        currentStatus =
                                            reader["Status"].ToString();
                                    }
                                }
                            }

                            // Если найдены дубли ведомости — пропускаем
                            if (payrollCount > 1)
                            {
                                skipped++;
                                continue;
                            }

                            // Обновление существующей ведомости
                            if (payrollCount == 1)
                            {
                                // Утверждённую ведомость не изменяем
                                if (currentStatus == "Утверждено")
                                {
                                    skipped++;
                                    continue;
                                }

                                if (values.Count == 0)
                                {
                                    skipped++;
                                    continue;
                                }

                                List<string> assignments =
                                    new List<string>();

                                using (SqlCommand cmd = new SqlCommand())
                                {
                                    cmd.Connection = con;
                                    cmd.Transaction = transaction;

                                    foreach (var item in values)
                                    {
                                        // Имена столбцов берутся только из fieldMap
                                        assignments.Add(
                                            item.Key + " = @" + item.Key);

                                        cmd.Parameters.Add(
                                            "@" + item.Key,
                                            SqlDbType.Decimal).Value = item.Value;
                                    }

                                    cmd.Parameters.Add(
                                        "@payrollID", SqlDbType.Int).Value =
                                        payrollID;

                                    cmd.CommandText =
                                        "UPDATE Payroll SET " +
                                        string.Join(", ", assignments) +
                                        " WHERE PayrollID = @payrollID";

                                    cmd.ExecuteNonQuery();
                                }

                                updated++;
                            }
                            else
                            {
                                // Создание новой ведомости
                                string insertQuery = @"
                            INSERT INTO Payroll
                            (
                                EmployeeID,
                                PeriodStart,
                                PeriodEnd,
                                HoursWorked,
                                OvertimeHours,
                                WorkAmount,
                                PositionSalary,
                                TimeSalary,
                                PieceSalary,
                                TotalSalary,
                                Bonus,
                                TaxAmount,
                                AdvanceAmount,
                                NetSalary,
                                CalculatedBy,
                                CalculationDate,
                                Status
                            )
                            VALUES
                            (
                                @employee,
                                @start,
                                @end,
                                @hours,
                                @overtime,
                                @workAmount,
                                @positionSalary,
                                @timeSalary,
                                @pieceSalary,
                                @totalSalary,
                                @bonus,
                                @tax,
                                @advance,
                                @net,
                                @user,
                                GETDATE(),
                                N'На проверке'
                            )";

                                using (SqlCommand cmd = new SqlCommand(
                                    insertQuery, con, transaction))
                                {
                                    cmd.Parameters.Add(
                                        "@employee", SqlDbType.Int).Value =
                                        employeeID;

                                    cmd.Parameters.Add(
                                        "@start", SqlDbType.Date).Value =
                                        periodStart.Date;

                                    cmd.Parameters.Add(
                                        "@end", SqlDbType.Date).Value =
                                        periodEnd.Date;

                                    cmd.Parameters.Add(
                                        "@user", SqlDbType.Int).Value = userID;

                                    string[] fields =
                                    {
                                "HoursWorked",
                                "OvertimeHours",
                                "WorkAmount",
                                "PositionSalary",
                                "TimeSalary",
                                "PieceSalary",
                                "TotalSalary",
                                "Bonus",
                                "TaxAmount",
                                "AdvanceAmount",
                                "NetSalary"
                            };

                                    string[] parameters =
                                    {
                                "@hours",
                                "@overtime",
                                "@workAmount",
                                "@positionSalary",
                                "@timeSalary",
                                "@pieceSalary",
                                "@totalSalary",
                                "@bonus",
                                "@tax",
                                "@advance",
                                "@net"
                            };

                                    for (int i = 0; i < fields.Length; i++)
                                    {
                                        decimal value = values.ContainsKey(fields[i])
                                            ? values[fields[i]]
                                            : 0m;

                                        cmd.Parameters.Add(
                                            parameters[i], SqlDbType.Decimal).Value =
                                            value;
                                    }

                                    cmd.ExecuteNonQuery();
                                }

                                inserted++;
                            }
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

            LoadPayroll();

            MessageBox.Show(
                "Импорт завершён.\n\n" +
                "Добавлено: " + inserted + "\n" +
                "Обновлено: " + updated + "\n" +
                "Пропущено: " + skipped,
                "Результат импорта",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private bool TryParseImportDecimal(string value, out decimal result)
        {
            result = 0;

            if (string.IsNullOrWhiteSpace(value))
                return false;

            value = value.Trim()
                .Replace("\u00A0", "")
                .Replace(" ", "");

            if (decimal.TryParse(
                value,
                NumberStyles.Any,
                CultureInfo.GetCultureInfo("ru-RU"),
                out result))
                return true;

            return decimal.TryParse(
                value,
                NumberStyles.Any,
                CultureInfo.InvariantCulture,
                out result);
        }

        private bool TryReadExcelPeriod(
    string filePath,
    out DateTime periodStart,
    out DateTime periodEnd)
        {
            periodStart = DateTime.MinValue;
            periodEnd = DateTime.MinValue;

            using (var workbook = new XLWorkbook(filePath))
            {
                var worksheet = workbook.Worksheet(1);

                // В B2 находится период отчёта
                string periodText = worksheet.Cell("B2")
                    .GetFormattedString().Trim();

                // Убираем подпись "Период:", если она присутствует
                periodText = periodText.Replace("Период:", "").Trim();

                string[] separators = { "—", "–", "-" };

                string[] parts = periodText.Split(
                    separators,
                    StringSplitOptions.RemoveEmptyEntries);

                if (parts.Length != 2)
                    return false;

                string format = "dd.MM.yyyy";

                if (!DateTime.TryParseExact(
                    parts[0].Trim(),
                    format,
                    CultureInfo.GetCultureInfo("ru-RU"),
                    DateTimeStyles.None,
                    out periodStart))
                    return false;

                if (!DateTime.TryParseExact(
                    parts[1].Trim(),
                    format,
                    CultureInfo.GetCultureInfo("ru-RU"),
                    DateTimeStyles.None,
                    out periodEnd))
                    return false;
            }

            return periodEnd >= periodStart;
        }


        private void ExportSpecialWord(
    DataTable dt,
    DateTime startDate,
    DateTime endDate,
    string title,
    string filePath)
        {
            using (var wordDocument =
                DocumentFormat.OpenXml.Packaging.WordprocessingDocument.Create(
                    filePath,
                    DocumentFormat.OpenXml.WordprocessingDocumentType.Document))
            {
                var mainPart = wordDocument.AddMainDocumentPart();

                mainPart.Document =
                    new DocumentFormat.OpenXml.Wordprocessing.Document();

                var body = mainPart.Document.AppendChild(
                    new DocumentFormat.OpenXml.Wordprocessing.Body());

                var heading = new DocumentFormat.OpenXml.Wordprocessing.Paragraph(
                    new DocumentFormat.OpenXml.Wordprocessing.Run(
                        new DocumentFormat.OpenXml.Wordprocessing.Text(title)));

                heading.ParagraphProperties =
                    new DocumentFormat.OpenXml.Wordprocessing.ParagraphProperties(
                        new DocumentFormat.OpenXml.Wordprocessing.Justification
                        {
                            Val = DocumentFormat.OpenXml.Wordprocessing.JustificationValues.Center
                        });

                heading.ParagraphProperties.Append(
                    new DocumentFormat.OpenXml.Wordprocessing.ParagraphMarkRunProperties(
                        new DocumentFormat.OpenXml.Wordprocessing.RunFonts
                        {
                            Ascii = "Arial",
                            HighAnsi = "Arial"
                        }));

                body.Append(heading);

                body.Append(CreateWordParagraph(
                    "Период: " + startDate.ToString("dd.MM.yyyy") +
                    " — " + endDate.ToString("dd.MM.yyyy")));

                body.Append(CreateWordParagraph(
                    "Дата формирования: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm")));

                body.Append(CreateWordParagraph("Роль: " + userRole));

                var table = new DocumentFormat.OpenXml.Wordprocessing.Table();

                var borders =
                    new DocumentFormat.OpenXml.Wordprocessing.TableBorders(
                        new DocumentFormat.OpenXml.Wordprocessing.TopBorder
                        {
                            Val = DocumentFormat.OpenXml.Wordprocessing.BorderValues.Single,
                            Size = 4
                        },
                        new DocumentFormat.OpenXml.Wordprocessing.BottomBorder
                        {
                            Val = DocumentFormat.OpenXml.Wordprocessing.BorderValues.Single,
                            Size = 4
                        },
                        new DocumentFormat.OpenXml.Wordprocessing.LeftBorder
                        {
                            Val = DocumentFormat.OpenXml.Wordprocessing.BorderValues.Single,
                            Size = 4
                        },
                        new DocumentFormat.OpenXml.Wordprocessing.RightBorder
                        {
                            Val = DocumentFormat.OpenXml.Wordprocessing.BorderValues.Single,
                            Size = 4
                        },
                        new DocumentFormat.OpenXml.Wordprocessing.InsideHorizontalBorder
                        {
                            Val = DocumentFormat.OpenXml.Wordprocessing.BorderValues.Single,
                            Size = 4
                        },
                        new DocumentFormat.OpenXml.Wordprocessing.InsideVerticalBorder
                        {
                            Val = DocumentFormat.OpenXml.Wordprocessing.BorderValues.Single,
                            Size = 4
                        });

                table.AppendChild(
                    new DocumentFormat.OpenXml.Wordprocessing.TableProperties(borders));

                // Заголовки таблицы
                var headerRow =
                    new DocumentFormat.OpenXml.Wordprocessing.TableRow();

                foreach (DataColumn column in dt.Columns)
                {
                    var cell = new DocumentFormat.OpenXml.Wordprocessing.TableCell();

                    cell.Append(CreateWordParagraph(column.ColumnName));
                    headerRow.Append(cell);
                }

                table.Append(headerRow);

                // Данные
                foreach (DataRow dataRow in dt.Rows)
                {
                    var row = new DocumentFormat.OpenXml.Wordprocessing.TableRow();

                    for (int i = 0; i < dt.Columns.Count; i++)
                    {
                        var cell =
                            new DocumentFormat.OpenXml.Wordprocessing.TableCell();

                        cell.Append(CreateWordParagraph(
                            FormatReportValue(dataRow[i], dt.Columns[i].DataType)));

                        row.Append(cell);
                    }

                    table.Append(row);
                }

                // Итоговая строка
                var totalRow =
                    new DocumentFormat.OpenXml.Wordprocessing.TableRow();

                for (int i = 0; i < dt.Columns.Count; i++)
                {
                    string value = "";

                    if (i == 0)
                    {
                        value = "ИТОГО";
                    }
                    else if (IsNumericReportColumn(dt.Columns[i].DataType))
                    {
                        decimal sum = 0;

                        foreach (DataRow dataRow in dt.Rows)
                        {
                            if (dataRow[i] != DBNull.Value)
                                sum += Convert.ToDecimal(dataRow[i]);
                        }

                        value = sum.ToString("N2");
                    }

                    var cell =
                        new DocumentFormat.OpenXml.Wordprocessing.TableCell();

                    cell.Append(CreateWordParagraph(value));
                    totalRow.Append(cell);
                }

                table.Append(totalRow);
                body.Append(table);

                body.Append(CreateWordParagraph(
                    "Бухгалтер: ______________________________"));

                body.Append(CreateWordParagraph(
                    "Главный бухгалтер: ______________________________"));

                body.Append(CreateWordParagraph(
                    "Дата: ______________________________"));

                var sectionProperties =
                    new DocumentFormat.OpenXml.Wordprocessing.SectionProperties();

                sectionProperties.Append(
                    new DocumentFormat.OpenXml.Wordprocessing.PageSize
                    {
                        Width = 16838U,
                        Height = 11906U,
                        Orient =
                            DocumentFormat.OpenXml.Wordprocessing.PageOrientationValues.Landscape
                    });

                sectionProperties.Append(
                    new DocumentFormat.OpenXml.Wordprocessing.PageMargin
                    {
                        Top = 500,
                        Bottom = 500,
                        Left = 400,
                        Right = 400,
                        Header = 300,
                        Footer = 300
                    });

                body.Append(sectionProperties);

                // Уменьшаем шрифт таблицы
                foreach (var run in table.Descendants<
                    DocumentFormat.OpenXml.Wordprocessing.Run>())
                {
                    if (run.RunProperties == null)
                    {
                        run.RunProperties =
                            new DocumentFormat.OpenXml.Wordprocessing.RunProperties();
                    }

                    run.RunProperties.FontSize =
                        new DocumentFormat.OpenXml.Wordprocessing.FontSize
                        {
                            Val = "14"
                        };

                    run.RunProperties.RunFonts =
                        new DocumentFormat.OpenXml.Wordprocessing.RunFonts
                        {
                            Ascii = "Arial",
                            HighAnsi = "Arial"
                        };
                }

                mainPart.Document.Save();
            }
        }

        private DocumentFormat.OpenXml.Wordprocessing.Paragraph CreateWordParagraph(
            string text)
        {
            return new DocumentFormat.OpenXml.Wordprocessing.Paragraph(
                new DocumentFormat.OpenXml.Wordprocessing.Run(
                    new DocumentFormat.OpenXml.Wordprocessing.Text(text ?? "")));
        }
        private void ExportSpecialPdf(
    DataTable dt,
    DateTime startDate,
    DateTime endDate,
    string title,
    string filePath)
        {
            MigraDoc.PredefinedFontsAndChars.ErrorFontName = "Arial";

            var document =
                new MigraDoc.DocumentObjectModel.Document();

            document.Info.Title = title;

            var section = document.AddSection();

            section.PageSetup.Orientation =
                MigraDoc.DocumentObjectModel.Orientation.Landscape;

            section.PageSetup.TopMargin =
                MigraDoc.DocumentObjectModel.Unit.FromCentimeter(1.5);

            section.PageSetup.BottomMargin =
                MigraDoc.DocumentObjectModel.Unit.FromCentimeter(1.5);

            section.PageSetup.LeftMargin =
                MigraDoc.DocumentObjectModel.Unit.FromCentimeter(1);

            section.PageSetup.RightMargin =
                MigraDoc.DocumentObjectModel.Unit.FromCentimeter(1);

            var heading = section.AddParagraph(title);

            heading.Format.Font.Name = "Arial";
            heading.Format.Font.Size = 14;
            heading.Format.Font.Bold = true;
            heading.Format.Alignment =
                MigraDoc.DocumentObjectModel.ParagraphAlignment.Center;

            section.AddParagraph(
                "Период: " + startDate.ToString("dd.MM.yyyy") +
                " — " + endDate.ToString("dd.MM.yyyy"));

            section.AddParagraph(
                "Дата формирования: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm"));

            section.AddParagraph("Роль: " + userRole);
            section.AddParagraph("");

            var table = section.AddTable();

            table.Borders.Width = 0.5;
            table.Rows.LeftIndent = 0;

            double columnWidth = 25.0 / dt.Columns.Count;

            for (int i = 0; i < dt.Columns.Count; i++)
            {
                var column = table.AddColumn(
                    MigraDoc.DocumentObjectModel.Unit.FromCentimeter(columnWidth));

                column.Format.Alignment =
                    MigraDoc.DocumentObjectModel.ParagraphAlignment.Center;
            }

            var header = table.AddRow();

            header.HeadingFormat = true;
            header.Shading.Color =
                MigraDoc.DocumentObjectModel.Colors.LightGray;

            header.Format.Font.Bold = true;
            header.Format.Font.Size = 7;

            for (int i = 0; i < dt.Columns.Count; i++)
                header.Cells[i].AddParagraph(dt.Columns[i].ColumnName);

            foreach (DataRow dataRow in dt.Rows)
            {
                var row = table.AddRow();
                row.Format.Font.Size = 7;

                for (int i = 0; i < dt.Columns.Count; i++)
                {
                    row.Cells[i].AddParagraph(
                        FormatReportValue(dataRow[i], dt.Columns[i].DataType));
                }
            }

            var totalRow = table.AddRow();

            totalRow.Format.Font.Bold = true;
            totalRow.Format.Font.Size = 7;
            totalRow.Shading.Color =
                MigraDoc.DocumentObjectModel.Colors.LightGray;

            totalRow.Cells[0].AddParagraph("ИТОГО");

            for (int i = 1; i < dt.Columns.Count; i++)
            {
                if (!IsNumericReportColumn(dt.Columns[i].DataType))
                {
                    totalRow.Cells[i].AddParagraph("");
                    continue;
                }

                decimal sum = 0;

                foreach (DataRow dataRow in dt.Rows)
                {
                    if (dataRow[i] != DBNull.Value)
                        sum += Convert.ToDecimal(dataRow[i]);
                }

                totalRow.Cells[i].AddParagraph(sum.ToString("N2"));
            }

            section.AddParagraph("");
            section.AddParagraph("Бухгалтер: __________________________");
            section.AddParagraph("");
            section.AddParagraph("Главный бухгалтер: __________________________");
            section.AddParagraph("");
            section.AddParagraph("Дата: __________________________");

            var renderer =
                new MigraDoc.Rendering.PdfDocumentRenderer();

            renderer.Document = document;
            renderer.RenderDocument();
            renderer.PdfDocument.Save(filePath);
        }
        private DataTable ReadExcelFile(string filePath)
        {
            DataTable dt = new DataTable();

            using (var workbook = new XLWorkbook(filePath))
            {
                var worksheet = workbook.Worksheet(1);
                var usedRange = worksheet.RangeUsed();

                if (usedRange == null)
                    throw new Exception("Файл Excel пуст.");

                int firstRow = usedRange.FirstRow().RowNumber();
                int lastRow = usedRange.LastRow().RowNumber();
                int firstColumn = usedRange.FirstColumn().ColumnNumber();
                int lastColumn = usedRange.LastColumn().ColumnNumber();

                // Ищем строку заголовков по названию столбца "Сотрудник"
                int headerRow = -1;

                for (int row = firstRow; row <= lastRow; row++)
                {
                    for (int col = firstColumn; col <= lastColumn; col++)
                    {
                        string value = worksheet.Cell(row, col)
                            .GetString().Trim();

                        if (value.Equals("Сотрудник",
                            StringComparison.OrdinalIgnoreCase))
                        {
                            headerRow = row;
                            break;
                        }
                    }

                    if (headerRow != -1)
                        break;
                }

                if (headerRow == -1)
                    throw new Exception("Не найдена строка заголовков отчёта.");

                // Сохраняем названия столбцов и их номера
                Dictionary<int, string> columns =
                    new Dictionary<int, string>();

                for (int col = firstColumn; col <= lastColumn; col++)
                {
                    string columnName = worksheet.Cell(headerRow, col)
                        .GetString().Trim();

                    if (!string.IsNullOrWhiteSpace(columnName) &&
                        !dt.Columns.Contains(columnName))
                    {
                        dt.Columns.Add(columnName);
                        columns.Add(col, columnName);
                    }
                }

                // Читаем строки с данными
                for (int row = headerRow + 1; row <= lastRow; row++)
                {
                    DataRow dataRow = dt.NewRow();
                    bool hasData = false;

                    foreach (var column in columns)
                    {
                        string value = worksheet.Cell(row, column.Key)
                            .GetFormattedString().Trim();

                        if (!string.IsNullOrWhiteSpace(value))
                        {
                            dataRow[column.Value] = value;
                            hasData = true;
                        }
                    }

                    // Не добавляем строку ИТОГО
                    if (dataRow.Table.Columns.Contains("№") &&
                        dataRow["№"].ToString().Trim()
                            .Equals("ИТОГО", StringComparison.OrdinalIgnoreCase))
                    {
                        break;
                    }

                    if (hasData)
                        dt.Rows.Add(dataRow);
                }
            }

            return dt;


        }

        private bool IsNumericReportColumn(Type type)
        {
            return type == typeof(int) ||
                   type == typeof(long) ||
                   type == typeof(decimal) ||
                   type == typeof(double) ||
                   type == typeof(float) ||
                   type == typeof(short);
        }

        private string FormatReportValue(object value, Type type)
        {
            if (value == null || value == DBNull.Value)
                return "";

            if (type == typeof(DateTime))
                return Convert.ToDateTime(value).ToString("dd.MM.yyyy");

            if (IsNumericReportColumn(type))
                return Convert.ToDecimal(value).ToString("N2");

            return Convert.ToString(value);
        }
        private void ExportSpecialExcel(
    DataTable dt,
    DateTime startDate,
    DateTime endDate,
    string title,
    string filePath)
        {
            using (XLWorkbook workbook = new XLWorkbook())
            {
                var ws = workbook.Worksheets.Add("Отчёт");

                int lastColumn = dt.Columns.Count;
                string lastLetter = XLHelper.GetColumnLetterFromNumber(lastColumn);

                ws.Cell("A1").Value = title;
                ws.Range("A1:" + lastLetter + "1").Merge();

                ws.Cell("A1").Style.Font.Bold = true;
                ws.Cell("A1").Style.Font.FontSize = 16;
                ws.Cell("A1").Style.Alignment.Horizontal =
                    XLAlignmentHorizontalValues.Center;

                ws.Cell("A2").Value = "Период:";
                ws.Cell("B2").Value =
                    startDate.ToString("dd.MM.yyyy") + " — " +
                    endDate.ToString("dd.MM.yyyy");

                ws.Cell("A3").Value = "Дата формирования:";
                ws.Cell("B3").Value = DateTime.Now.ToString("dd.MM.yyyy HH:mm");

                ws.Cell("A4").Value = "Роль:";
                ws.Cell("B4").Value = userRole;

                ws.Cell("A5").InsertTable(dt);

                int totalRow = dt.Rows.Count + 6;

                ws.Cell(totalRow, 1).Value = "ИТОГО";

                for (int col = 1; col <= dt.Columns.Count; col++)
                {
                    if (IsNumericReportColumn(dt.Columns[col - 1].DataType))
                    {
                        string letter = XLHelper.GetColumnLetterFromNumber(col);

                        ws.Cell(totalRow, col).FormulaA1 =
                            "SUM(" + letter + "6:" +
                            letter + (totalRow - 1) + ")";

                        ws.Column(col).Style.NumberFormat.Format = "#,##0.00";
                    }
                }

                ws.Row(totalRow).Style.Font.Bold = true;
                ws.Row(totalRow).Style.Fill.BackgroundColor = XLColor.LightGray;

                ws.Range(5, 1, 5, lastColumn).Style.Font.Bold = true;
                ws.Range(5, 1, 5, lastColumn).Style.Fill.BackgroundColor =
                    XLColor.LightGray;

                ws.Range(5, 1, totalRow, lastColumn)
                    .Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

                ws.Range(5, 1, totalRow, lastColumn)
                    .Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                ws.Columns().AdjustToContents();

                int signatureRow = totalRow + 3;

                ws.Cell(signatureRow, 1).Value =
                    "Бухгалтер: __________________________";

                ws.Cell(signatureRow + 2, 1).Value =
                    "Главный бухгалтер: __________________________";

                ws.Cell(signatureRow + 4, 1).Value =
                    "Дата: __________________________";

                workbook.SaveAs(filePath);
            }
        }
        private void GenerateSpecialReport(bool advancesOnly, string format)
        {
            DateTime startDate = dtpPeriodStart.Value.Date;
            DateTime endDate = dtpPeriodEnd.Value.Date;

            if (startDate > endDate)
            {
                MessageBox.Show("Неверно указан период.");
                return;
            }

            if (userRole != "Бухгалтер" &&
                userRole != "Главный бухгалтер")
            {
                MessageBox.Show("Нет прав на формирование отчёта.");
                return;
            }

            if (userRole == "Главный бухгалтер" &&
                !IsPeriodApproved(startDate, endDate))
            {
                MessageBox.Show(
                    "В выбранном периоде есть неутверждённые ведомости.",
                    "Отчёт недоступен",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            DataTable dt = LoadSpecialPayrollReport(
                startDate,
                endDate,
                advancesOnly);

            if (dt == null || dt.Rows.Count == 0)
                return;

            string reportName = advancesOnly
                ? "Отчёт_по_авансам"
                : "Отчёт_по_зарплате_без_вычета_аванса";

            string extension = format == "PDF"
                ? ".pdf"
                : format == "XLSX"
                    ? ".xlsx"
                    : ".docx";

            SaveFileDialog dialog = new SaveFileDialog
            {
                Filter = format + " файл (*" + extension + ")|*" + extension,
                FileName = reportName + "_" +
                           startDate.ToString("yyyy_MM") + extension
            };

            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            string title = advancesOnly
                ? "ОТЧЁТ ПО АВАНСАМ"
                : "ОТЧЁТ ПО ЗАРАБОТНОЙ ПЛАТЕ БЕЗ ВЫЧЕТА АВАНСА";

            try
            {
                if (format == "XLSX")
                    ExportSpecialExcel(dt, startDate, endDate, title, dialog.FileName);
                else if (format == "PDF")
                    ExportSpecialPdf(dt, startDate, endDate, title, dialog.FileName);
                else if (format == "DOCX")
                    ExportSpecialWord(dt, startDate, endDate, title, dialog.FileName);

                MessageBox.Show(
                    "Отчёт успешно сформирован:\n" + dialog.FileName,
                    "Готово",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка формирования отчёта:\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnAdvancePdf_Click(object sender, EventArgs e)
        {
            GenerateSpecialReport(true, "PDF");
        }

        private void btnAdvanceExcel_Click(object sender, EventArgs e)
        {
            GenerateSpecialReport(true, "XLSX");
        }

        private void btnAdvanceWord_Click(object sender, EventArgs e)
        {
            GenerateSpecialReport(true, "DOCX");
        }

        private void btnSalaryPdf_Click(object sender, EventArgs e)
        {
            GenerateSpecialReport(false, "PDF");
        }

        private void btnSalaryExcel_Click(object sender, EventArgs e)
        {
            GenerateSpecialReport(false, "XLSX");
        }

        private void btnSalaryWord_Click(object sender, EventArgs e)
        {
            GenerateSpecialReport(false, "DOCX");
        }

        private void btnOpenEmployeePlan_Click(object sender, EventArgs e)
        {
            if (dgvPayroll.CurrentRow == null)
            {
                MessageBox.Show("Сначала выберите сотрудника в таблице расчёта.",
                    "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int employeeID = Convert.ToInt32(
                    dgvPayroll.CurrentRow.Cells["EmployeeID"].Value);

                DateTime periodStart = Convert.ToDateTime(
                    dgvPayroll.CurrentRow.Cells["PeriodStart"].Value);

                bool isChief = userRole == "Главный бухгалтер";

                using (EmployeePlanForm form = new EmployeePlanForm(isChief))
                {
                    form.SetSelectedEmployee(employeeID, periodStart);
                    form.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось открыть план сотрудника: " + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnOpenAdvance_Click(object sender, EventArgs e)
        {
            if (dgvPayroll.CurrentRow == null)
            {
                MessageBox.Show("Сначала выберите сотрудника в таблице расчёта.",
                    "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int employeeID = Convert.ToInt32(
                    dgvPayroll.CurrentRow.Cells["EmployeeID"].Value);

                DateTime periodStart = Convert.ToDateTime(
                    dgvPayroll.CurrentRow.Cells["PeriodStart"].Value);

                DateTime periodEnd = Convert.ToDateTime(
                    dgvPayroll.CurrentRow.Cells["PeriodEnd"].Value);

                using (AdvanceForm form = new AdvanceForm())
                {
                    form.SetSelectedEmployee(employeeID, periodStart, periodEnd);
                    form.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось открыть аванс: " + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}