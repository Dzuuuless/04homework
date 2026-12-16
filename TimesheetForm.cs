using ClosedXML.Excel;
using DocumentFormat.OpenXml;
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
using System.Data.Common;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using UglyToad.PdfPig;
using Document = MigraDoc.DocumentObjectModel.Document;
using Orientation = MigraDoc.DocumentObjectModel.Orientation;
using Paragraph = MigraDoc.DocumentObjectModel.Paragraph;
using Table = MigraDoc.DocumentObjectModel.Tables.Table;
using Text = MigraDoc.DocumentObjectModel.Text;

namespace PayrollSystem.Forms
{
    public partial class TimesheetForm : Form
    {
        private readonly string[] monthNames =
        {
            "Январь", "Февраль", "Март", "Апрель",
            "Май", "Июнь", "Июль", "Август",
            "Сентябрь", "Октябрь", "Ноябрь", "Декабрь"
        };

        public TimesheetForm()
        {
            InitializeComponent();

            StartPosition = FormStartPosition.CenterScreen;

            cmbMonth.Items.Clear();
            cmbMonth.Items.AddRange(monthNames);
            cmbMonth.SelectedIndex = DateTime.Now.Month - 1;

            numYear.Value = DateTime.Now.Year;


            btnGenerate.Click += btnGenerate_Click;
            btnConfirm.Click += btnConfirm_Click;
            btnEdit.Click += btnEdit_Click;
            btnRefresh.Click += (s, e) => LoadMonthlyTimesheet();
            btnClose.Click += (s, e) => Close();
            btnTimesheetImport.Click += btnTimesheetImport_Click;

            btnTimesheetPdf.Click += btnTimesheetPdf_Click;
            btnTimesheetExcel.Click += btnTimesheetExcel_Click;
            btnTimesheetWord.Click += btnTimesheetWord_Click;

            dgvTimesheets.ReadOnly = true;
            dgvTimesheets.AllowUserToAddRows = false;
            dgvTimesheets.AllowUserToDeleteRows = false;
            dgvTimesheets.SelectionMode =
                DataGridViewSelectionMode.CellSelect;
            dgvTimesheets.MultiSelect = false;
            dgvTimesheets.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.None;

            dgvTimesheets.CellDoubleClick +=
                (s, e) => EditSelectedCell();

            LoadMonthlyTimesheet();
        }

        private DateTime GetSelectedMonth()
        {
            return new DateTime(
                Convert.ToInt32(numYear.Value),
                cmbMonth.SelectedIndex + 1,
                1);
        }

        private class TimesheetImportRow
        {
            public int EmployeeID;
            public DateTime WorkDate;
            public decimal HoursWorked;
            public decimal OvertimeHours;
            public int ExcelRow;
        }

        // Формирование табеля за выбранный месяц
        private void btnGenerate_Click(object sender, EventArgs e)
        {
            if (cmbMonth.SelectedIndex < 0)
            {
                MessageBox.Show("Выберите месяц.");
                return;
            }

            DateTime monthStart = GetSelectedMonth();
            DateTime monthEnd = monthStart.AddMonths(1);

            try
            {
                using (SqlConnection con = DB.GetConnection())
                {
                    con.Open();

                    // Проверяем наличие всех дат месяца
                    SqlCommand checkCmd = new SqlCommand(
                        @"SELECT COUNT(*)
                          FROM ProductionCalendar
                          WHERE CalendarDate >= @start
                            AND CalendarDate < @end",
                        con);

                    checkCmd.Parameters.AddWithValue(
                        "@start", monthStart);

                    checkCmd.Parameters.AddWithValue(
                        "@end", monthEnd);

                    int calendarDays =
                        Convert.ToInt32(checkCmd.ExecuteScalar());

                    int daysInMonth =
                        DateTime.DaysInMonth(
                            monthStart.Year,
                            monthStart.Month);

                    if (calendarDays != daysInMonth)
                    {
                        MessageBox.Show(
                            "В производственном календаре отсутствуют " +
                            "некоторые даты выбранного месяца.\n" +
                            "Сначала заполните производственный календарь.",
                            "Календарь не заполнен",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

                        return;
                    }

                    string query = @"
                        INSERT INTO Timesheets
                        (
                            EmployeeID,
                            WorkDate,
                            HoursWorked,
                            OvertimeHours,
                            Comment
                        )
                        SELECT
                            e.EmployeeID,
                            pc.CalendarDate,

                            CASE
                                WHEN pc.IsWorkingDay = 1
                                 AND
                                 (
                                    CASE
                                        WHEN DATEDIFF(
                                            DAY,
                                            '19000101',
                                            pc.CalendarDate
                                        ) % 7 = 0
                                            THEN ws.WorkMonday

                                        WHEN DATEDIFF(
                                            DAY,
                                            '19000101',
                                            pc.CalendarDate
                                        ) % 7 = 1
                                            THEN ws.WorkTuesday

                                        WHEN DATEDIFF(
                                            DAY,
                                            '19000101',
                                            pc.CalendarDate
                                        ) % 7 = 2
                                            THEN ws.WorkWednesday

                                        WHEN DATEDIFF(
                                            DAY,
                                            '19000101',
                                            pc.CalendarDate
                                        ) % 7 = 3
                                            THEN ws.WorkThursday

                                        WHEN DATEDIFF(
                                            DAY,
                                            '19000101',
                                            pc.CalendarDate
                                        ) % 7 = 4
                                            THEN ws.WorkFriday

                                        WHEN DATEDIFF(
                                            DAY,
                                            '19000101',
                                            pc.CalendarDate
                                        ) % 7 = 5
                                            THEN ws.WorkSaturday

                                        ELSE ws.WorkSunday
                                    END
                                 ) = 1

                                THEN
                                    CASE
                                        WHEN ws.HoursPerDay < pc.WorkHours
                                            THEN ws.HoursPerDay
                                        ELSE pc.WorkHours
                                    END

                                ELSE 0
                            END,

                            0,
                            pc.CalendarComment

                        FROM Employees e

                        INNER JOIN WorkSchedules ws
                            ON e.ScheduleID = ws.ScheduleID

                        CROSS JOIN ProductionCalendar pc

                        WHERE pc.CalendarDate >= @start
                            AND pc.CalendarDate < @end

                          AND NOT EXISTS
                          (
                              SELECT 1
                              FROM Timesheets t
                              WHERE t.EmployeeID = e.EmployeeID
                                AND t.WorkDate = pc.CalendarDate
                          )";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue(
                        "@start", monthStart);

                    cmd.Parameters.AddWithValue(
                        "@end", monthEnd);

                    int inserted = cmd.ExecuteNonQuery();

                    MessageBox.Show(
                        "Табель сформирован.\n" +
                        "Создано записей: " + inserted,
                        "Формирование табеля",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }

                LoadMonthlyTimesheet();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка формирования табеля:\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Отображение табеля в виде сетки
        private void LoadMonthlyTimesheet()
        {
            if (cmbMonth.SelectedIndex < 0)
                return;

            DateTime monthStart = GetSelectedMonth();

            int daysInMonth = DateTime.DaysInMonth(
                monthStart.Year,
                monthStart.Month);

            DataTable dt = new DataTable();

            dt.Columns.Add("EmployeeID", typeof(int));
            dt.Columns.Add("Employee", typeof(string));

            for (int day = 1; day <= daysInMonth; day++)
            {
                dt.Columns.Add(
                    "Day_" + day,
                    typeof(decimal));
            }

            dt.Columns.Add("TotalHours", typeof(decimal));

            Dictionary<int, DataRow> employeeRows =
                new Dictionary<int, DataRow>();

            using (SqlConnection con = DB.GetConnection())
            {
                con.Open();

                string employeesQuery = @"
                        SELECT
                            EmployeeID,
                            LastName + ' ' + FirstName +
                            CASE
                                WHEN MiddleName IS NOT NULL
                                 AND MiddleName <> ''
                                THEN ' ' + MiddleName
                                ELSE ''
                            END AS EmployeeName
                        FROM Employees
                        ORDER BY LastName, FirstName";

                using (SqlCommand cmd =
                    new SqlCommand(employeesQuery, con))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        DataRow row = dt.NewRow();

                        int employeeID =
                            Convert.ToInt32(reader["EmployeeID"]);

                        row["EmployeeID"] = employeeID;
                        row["Employee"] =
                            reader["EmployeeName"].ToString();

                        row["TotalHours"] = 0m;

                        dt.Rows.Add(row);

                        employeeRows.Add(employeeID, row);
                    }
                }

                string timesheetsQuery = @"
                    SELECT
                        TimesheetID,
                        EmployeeID,
                        WorkDate,
                        HoursWorked,
                        OvertimeHours,
                        IsConfirmed
                    FROM Timesheets
                    WHERE WorkDate >= @start
                      AND WorkDate < @end";

                using (SqlCommand cmd =
                    new SqlCommand(timesheetsQuery, con))
                {
                    cmd.Parameters.AddWithValue(
                        "@start", monthStart);

                    cmd.Parameters.AddWithValue(
                        "@end", monthStart.AddMonths(1));

                    using (SqlDataReader reader =
                        cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int employeeID =
                                Convert.ToInt32(reader["EmployeeID"]);

                            if (!employeeRows.ContainsKey(employeeID))
                                continue;

                            DateTime workDate =
                                Convert.ToDateTime(reader["WorkDate"]);

                            int day = workDate.Day;

                            decimal hours =
                                Convert.ToDecimal(reader["HoursWorked"]);

                            decimal overtime =
                                Convert.ToDecimal(reader["OvertimeHours"]);

                            DataRow row = employeeRows[employeeID];

                            row["Day_" + day] = hours;

                            row["TotalHours"] =
                                Convert.ToDecimal(row["TotalHours"]) +
                                hours + overtime;
                        }
                    }
                }
            }

            dgvTimesheets.DataSource = dt;

            dgvTimesheets.Columns["EmployeeID"].Visible = false;

            dgvTimesheets.Columns["Employee"].HeaderText =
                "Сотрудник";

            dgvTimesheets.Columns["Employee"].Width = 220;

            for (int day = 1; day <= daysInMonth; day++)
            {
                string columnName = "Day_" + day;

                DataGridViewColumn column =
                    dgvTimesheets.Columns[columnName];

                column.HeaderText = day.ToString();
                column.Width = 55;

                column.Tag = new DateTime(
                    monthStart.Year,
                    monthStart.Month,
                    day);
            }

            dgvTimesheets.Columns["TotalHours"].HeaderText =
                "Итого часов";

            dgvTimesheets.Columns["TotalHours"].Width = 100;
            dgvTimesheets.Columns["TotalHours"].ReadOnly = true;

            // Выделяем выходные и праздничные дни
            LoadCalendarTooltips(monthStart, daysInMonth);
        }

        private void AddWordCell(
     DocumentFormat.OpenXml.Wordprocessing.TableRow row,
     string value)
        {
            var cell = new DocumentFormat.OpenXml.Wordprocessing.TableCell(
                new DocumentFormat.OpenXml.Wordprocessing.Paragraph(
                    new DocumentFormat.OpenXml.Wordprocessing.Run(
                        new DocumentFormat.OpenXml.Wordprocessing.Text(value ?? "")
                        {
                            Space = SpaceProcessingModeValues.Preserve
                        })));

            cell.Append(
                new TableCellProperties(
                    new TableCellWidth
                    {
                        Type = TableWidthUnitValues.Auto
                    }));

            row.Append(cell);
        }



        private void ExportTimesheetWord(
      DataTable dt,
      DateTime monthStart,
      string filePath)
        {
            using (WordprocessingDocument wordDocument =
                WordprocessingDocument.Create(
                    filePath,
                    WordprocessingDocumentType.Document))
            {
                MainDocumentPart mainPart =
                    wordDocument.AddMainDocumentPart();

                mainPart.Document =
                    new DocumentFormat.OpenXml.Wordprocessing.Document();

                Body body = new Body();

                // Заголовок
                var title =
                    new DocumentFormat.OpenXml.Wordprocessing.Paragraph(
                        new ParagraphProperties(
                            new Justification
                            {
                                Val = JustificationValues.Center
                            }),
                        new DocumentFormat.OpenXml.Wordprocessing.Run(
                            new DocumentFormat.OpenXml.Wordprocessing.Text(
                                "ТАБЕЛЬ УЧЁТА РАБОЧЕГО ВРЕМЕНИ")));

                body.Append(title);

                // Период
                var period =
                    new DocumentFormat.OpenXml.Wordprocessing.Paragraph(
                        new DocumentFormat.OpenXml.Wordprocessing.Run(
                            new DocumentFormat.OpenXml.Wordprocessing.Text(
                                "Период: " +
                                monthNames[monthStart.Month - 1] +
                                " " + monthStart.Year)));

                body.Append(period);

                // Таблица
                var table =
                    new DocumentFormat.OpenXml.Wordprocessing.Table();

                var tableProperties = new TableProperties(
                    new TableBorders(
                        new TopBorder
                        {
                            Val = BorderValues.Single,
                            Size = 4
                        },
                        new BottomBorder
                        {
                            Val = BorderValues.Single,
                            Size = 4
                        },
                        new LeftBorder
                        {
                            Val = BorderValues.Single,
                            Size = 4
                        },
                        new RightBorder
                        {
                            Val = BorderValues.Single,
                            Size = 4
                        },
                        new InsideHorizontalBorder
                        {
                            Val = BorderValues.Single,
                            Size = 4
                        },
                        new InsideVerticalBorder
                        {
                            Val = BorderValues.Single,
                            Size = 4
                        }),
                    new TableWidth
                    {
                        Width = "5000",
                        Type = TableWidthUnitValues.Pct
                    },
                    new TableLayout
                    {
                        Type = TableLayoutValues.Fixed
                    });

                table.AppendChild(tableProperties);

                int daysInMonth = DateTime.DaysInMonth(
                    monthStart.Year,
                    monthStart.Month);

                // Заголовочная строка
                var header =
                    new DocumentFormat.OpenXml.Wordprocessing.TableRow();

                AddWordCell(header, "Сотрудник");

                for (int day = 1; day <= daysInMonth; day++)
                {
                    AddWordCell(header, day.ToString());
                }

                AddWordCell(header, "Обычные");
                AddWordCell(header, "Сверхурочные");
                AddWordCell(header, "Всего");

                table.Append(header);

                // Данные сотрудников
                foreach (DataRow dataRow in dt.Rows)
                {
                    var row =
                        new DocumentFormat.OpenXml.Wordprocessing.TableRow();

                    AddWordCell(
                        row,
                        dataRow["Employee"].ToString());

                    for (int day = 1; day <= daysInMonth; day++)
                    {
                        AddWordCell(
                            row,
                            dataRow["Day_" + day].ToString());
                    }

                    AddWordCell(
                        row,
                        dataRow["RegularTotal"].ToString());

                    AddWordCell(
                        row,
                        dataRow["OvertimeTotal"].ToString());

                    AddWordCell(
                        row,
                        dataRow["GrandTotal"].ToString());

                    table.Append(row);
                }

                body.Append(table);

                // Параметры страницы — альбомная ориентация A3
                body.Append(
                    new SectionProperties(
                        new DocumentFormat.OpenXml.Wordprocessing.PageSize
                        {
                            Width = 16838,
                            Height = 11906,
                            Orient = PageOrientationValues.Landscape
                        },
                        new PageMargin
                        {
                            Top = 567,
                            Bottom = 567,
                            Left = 567,
                            Right = 567
                        }));

                mainPart.Document.Append(body);
                mainPart.Document.Save();
            }
        }

        private void ExportTimesheetPdf(
    DataTable dt,
    DateTime monthStart,
    string filePath)
        {
            Document document = new Document();

            document.Info.Title = "Табель учёта рабочего времени";

            Section section = document.AddSection();

            section.PageSetup.Orientation =
                Orientation.Landscape;

            section.PageSetup.PageFormat = PageFormat.A3;

            section.PageSetup.LeftMargin =
                Unit.FromCentimeter(1);

            section.PageSetup.RightMargin =
                Unit.FromCentimeter(1);

            Paragraph title = section.AddParagraph(
                "ТАБЕЛЬ УЧЁТА РАБОЧЕГО ВРЕМЕНИ");

            title.Format.Font.Size = 14;
            title.Format.Font.Bold = true;
            title.Format.Alignment = ParagraphAlignment.Center;

            Paragraph period = section.AddParagraph(
                "Период: " +
                monthNames[monthStart.Month - 1] +
                " " + monthStart.Year);

            period.Format.Alignment = ParagraphAlignment.Center;
            period.Format.SpaceAfter = Unit.FromCentimeter(0.5);

            Table table = section.AddTable();

            table.Borders.Width = 0.5;

            table.AddColumn(Unit.FromCentimeter(4));

            int daysInMonth = DateTime.DaysInMonth(
                monthStart.Year,
                monthStart.Month);

            for (int i = 0; i < daysInMonth; i++)
                table.AddColumn(Unit.FromCentimeter(0.8));

            table.AddColumn(Unit.FromCentimeter(1.8));
            table.AddColumn(Unit.FromCentimeter(1.8));
            table.AddColumn(Unit.FromCentimeter(1.8));

            Row header = table.AddRow();
            header.Shading.Color = Colors.LightGray;
            header.Format.Font.Bold = true;

            header.Cells[0].AddParagraph("Сотрудник");

            for (int day = 1; day <= daysInMonth; day++)
                header.Cells[day].AddParagraph(day.ToString());

            header.Cells[daysInMonth + 1].AddParagraph("Обычные");
            header.Cells[daysInMonth + 2].AddParagraph("Сверхурочные");
            header.Cells[daysInMonth + 3].AddParagraph("Всего");

            foreach (DataRow dataRow in dt.Rows)
            {
                Row row = table.AddRow();

                row.Cells[0].AddParagraph(
                    dataRow["Employee"].ToString());

                for (int day = 1; day <= daysInMonth; day++)
                {
                    row.Cells[day].AddParagraph(
                        dataRow["Day_" + day].ToString());
                }

                row.Cells[daysInMonth + 1].AddParagraph(
                    dataRow["RegularTotal"].ToString());

                row.Cells[daysInMonth + 2].AddParagraph(
                    dataRow["OvertimeTotal"].ToString());

                row.Cells[daysInMonth + 3].AddParagraph(
                    dataRow["GrandTotal"].ToString());
            }

            PdfDocumentRenderer renderer =
                new PdfDocumentRenderer(true);

            renderer.Document = document;
            renderer.RenderDocument();
            renderer.PdfDocument.Save(filePath);
        }
        private void ExportTimesheetExcel(
    DataTable dt,
    DateTime monthStart,
    string filePath)
        {
            using (XLWorkbook workbook = new XLWorkbook())
            {
                var ws = workbook.Worksheets.Add("Табель");

                int lastColumn = dt.Columns.Count;

                ws.Cell(1, 1).Value =
                    "ТАБЕЛЬ УЧЁТА РАБОЧЕГО ВРЕМЕНИ";

                ws.Range(1, 1, 1, lastColumn).Merge();

                ws.Cell(2, 1).Value =
                    "Период: " +
                    monthNames[monthStart.Month - 1] +
                    " " + monthStart.Year;

                ws.Range(2, 1, 2, lastColumn).Merge();

                for (int col = 0; col < dt.Columns.Count; col++)
                {
                    string columnName = dt.Columns[col].ColumnName;

                    string header;

                    if (columnName == "EmployeeID")
                        header = "ID";
                    else if (columnName == "Employee")
                        header = "Сотрудник";
                    else if (columnName.StartsWith("Day_"))
                        header = columnName.Replace("Day_", "");
                    else if (columnName == "RegularTotal")
                        header = "Обычные часы";
                    else if (columnName == "OvertimeTotal")
                        header = "Сверхурочные";
                    else
                        header = "Всего часов";

                    ws.Cell(4, col + 1).Value = header;
                }

                for (int row = 0; row < dt.Rows.Count; row++)
                {
                    for (int col = 0; col < dt.Columns.Count; col++)
                    {
                        ws.Cell(row + 5, col + 1).Value =
                            dt.Rows[row][col] == DBNull.Value
                                ? ""
                                : dt.Rows[row][col].ToString();
                    }
                }

                ws.Column(1).Hide();
                ws.Row(4).Style.Font.Bold = true;
                ws.Row(4).Style.Alignment.Horizontal =
                    XLAlignmentHorizontalValues.Center;

                ws.Range(1, 1, 1, lastColumn)
                    .Style.Font.Bold = true;

                ws.Range(1, 1, 1, lastColumn)
                    .Style.Font.FontSize = 14;

                ws.Columns().AdjustToContents();

                ws.SheetView.FreezeRows(4);

                workbook.SaveAs(filePath);
            }
        }
        private void ExportTimesheet(string format)
        {
            if (cmbMonth.SelectedIndex < 0)
            {
                MessageBox.Show("Выберите месяц.");
                return;
            }

            DateTime monthStart = GetSelectedMonth();
            DateTime monthEnd = monthStart.AddMonths(1);

            try
            {
                DataTable dt = GetTimesheetReportData(
                    monthStart,
                    monthEnd);

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "За выбранный месяц записей табеля нет.");
                    return;
                }

                using (SaveFileDialog dialog = new SaveFileDialog())
                {
                    dialog.FileName =
                        "Табель_" +
                        monthNames[monthStart.Month - 1] + "_" +
                        monthStart.Year;

                    if (format == "PDF")
                    {
                        dialog.Filter = "PDF (*.pdf)|*.pdf";
                        dialog.FileName += ".pdf";
                    }
                    else if (format == "XLSX")
                    {
                        dialog.Filter = "Excel (*.xlsx)|*.xlsx";
                        dialog.FileName += ".xlsx";
                    }
                    else
                    {
                        dialog.Filter = "Word (*.docx)|*.docx";
                        dialog.FileName += ".docx";
                    }

                    if (dialog.ShowDialog() != DialogResult.OK)
                        return;

                    if (format == "PDF")
                        ExportTimesheetPdf(dt, monthStart, dialog.FileName);
                    else if (format == "XLSX")
                        ExportTimesheetExcel(dt, monthStart, dialog.FileName);
                    else
                        ExportTimesheetWord(dt, monthStart, dialog.FileName);
                }

                MessageBox.Show(
                    "Отчёт успешно сформирован.",
                    "Экспорт",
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
        private DataTable GetTimesheetReportData(
    DateTime monthStart,
    DateTime monthEnd)
        {
            DataTable dt = new DataTable();

            dt.Columns.Add("EmployeeID", typeof(int));
            dt.Columns.Add("Employee", typeof(string));

            int daysInMonth = DateTime.DaysInMonth(
                monthStart.Year,
                monthStart.Month);

            for (int day = 1; day <= daysInMonth; day++)
            {
                dt.Columns.Add("Day_" + day, typeof(string));
            }

            dt.Columns.Add("RegularTotal", typeof(decimal));
            dt.Columns.Add("OvertimeTotal", typeof(decimal));
            dt.Columns.Add("GrandTotal", typeof(decimal));

            using (SqlConnection con = DB.GetConnection())
            {
                con.Open();

                string query = @"
            SELECT
                e.EmployeeID,
                e.LastName + N' ' + e.FirstName +
                CASE
                    WHEN e.MiddleName IS NOT NULL
                     AND e.MiddleName <> N''
                    THEN N' ' + e.MiddleName
                    ELSE N''
                END AS EmployeeName,
                t.WorkDate,
                t.HoursWorked,
                t.OvertimeHours
            FROM Timesheets t
            INNER JOIN Employees e
                ON e.EmployeeID = t.EmployeeID
            WHERE t.WorkDate >= @start
          AND t.WorkDate < @end
        ORDER BY e.LastName, e.FirstName, t.WorkDate";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@start", SqlDbType.Date).Value =
                        monthStart.Date;

                    cmd.Parameters.Add("@end", SqlDbType.Date).Value =
                        monthEnd.Date;

                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable source = new DataTable();
                        adapter.Fill(source);

                        var employees = source.AsEnumerable()
                            .GroupBy(r => r.Field<int>("EmployeeID"));

                        foreach (var employee in employees)
                        {
                            DataRow row = dt.NewRow();

                            row["EmployeeID"] = employee.Key;
                            row["Employee"] =
                                employee.First().Field<string>("EmployeeName");

                            decimal regularTotal = 0;
                            decimal overtimeTotal = 0;

                            foreach (DataRow record in employee)
                            {
                                DateTime workDate =
                                    record.Field<DateTime>("WorkDate");

                                int day = workDate.Day;

                                decimal regular =
                                    record.Field<decimal>("HoursWorked");

                                decimal overtime =
                                    record.Field<decimal>("OvertimeHours");

                                row["Day_" + day] =
                                    regular.ToString("0.##") + " / " +
                                    overtime.ToString("0.##");

                                regularTotal += regular;
                                overtimeTotal += overtime;
                            }

                            row["RegularTotal"] = regularTotal;
                            row["OvertimeTotal"] = overtimeTotal;
                            row["GrandTotal"] =
                                regularTotal + overtimeTotal;

                            dt.Rows.Add(row);
                        }
                    }
                }
            }

            return dt;
        }

        // ИМПОРТ


        private void btnTimesheetImport_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "Excel файлы (*.xlsx)|*.xlsx";
                dialog.Title = "Импорт табеля рабочего времени";

                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                List<string> errors = new List<string>();
                List<TimesheetImportRow> importRows = new List<TimesheetImportRow>();

                try
                {
                    using (var workbook = new XLWorkbook(dialog.FileName))
                    {
                        var worksheet = workbook.Worksheet(1);

                        int headerRow = 0;
                        int employeeColumn = 0;

                        DateTime monthStart = DateTime.MinValue;

                        // Ищем период в Excel
                        foreach (var row in worksheet.RowsUsed())
                        {
                            foreach (var cell in row.CellsUsed())
                            {
                                string value = cell.GetString().Trim();

                                if (value.StartsWith(
                                    "Период:",
                                    StringComparison.OrdinalIgnoreCase))
                                {
                                    monthStart = ParseImportMonth(value);

                                    if (monthStart == DateTime.MinValue)
                                        errors.Add("Не удалось определить месяц и год.");

                                    break;
                                }
                            }

                            if (monthStart != DateTime.MinValue)
                                break;
                        }

                        if (monthStart == DateTime.MinValue)
                        {
                            MessageBox.Show(
                                "В Excel не найден период вида: Период: Декабрь 2026",
                                "Ошибка импорта",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);

                            return;
                        }

                        DateTime monthEnd = monthStart.AddMonths(1).AddDays(-1);

                        // Ищем строку заголовков
                        foreach (var row in worksheet.RowsUsed())
                        {
                            foreach (var cell in row.CellsUsed())
                            {
                                if (cell.GetString().Trim().Equals(
                                    "Сотрудник",
                                    StringComparison.OrdinalIgnoreCase))
                                {
                                    headerRow = row.RowNumber();
                                    employeeColumn = cell.Address.ColumnNumber;
                                    break;
                                }
                            }

                            if (headerRow > 0)
                                break;
                        }

                        if (headerRow == 0)
                        {
                            MessageBox.Show(
                                "Не найдена строка заголовков с колонкой «Сотрудник».",
                                "Ошибка импорта",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);

                            return;
                        }

                        // Получаем номера дней из заголовка
                        Dictionary<int, int> dayColumns = new Dictionary<int, int>();

                        foreach (var cell in worksheet.Row(headerRow).CellsUsed())
                        {
                            int day;

                            if (int.TryParse(cell.GetString().Trim(), out day)
                                && day >= 1
                                && day <= DateTime.DaysInMonth(
                                    monthStart.Year, monthStart.Month))
                            {
                                dayColumns[day] = cell.Address.ColumnNumber;
                            }
                        }

                        if (dayColumns.Count == 0)
                        {
                            MessageBox.Show(
                                "Не найдены колонки с днями месяца.",
                                "Ошибка импорта",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);

                            return;
                        }

                        // Загружаем активных сотрудников
                        Dictionary<string, int> employees =
                            new Dictionary<string, int>(
                                StringComparer.OrdinalIgnoreCase);

                        using (SqlConnection connection = DB.GetConnection())
                        {
                            connection.Open();

                            using (SqlCommand command = new SqlCommand(@"
                        SELECT
                            EmployeeID,
                            LTRIM(RTRIM(
                                LastName + ' ' +
                                FirstName + ' ' +
                                ISNULL(MiddleName, '')
                            )) AS FullName
                        FROM Employees",
                                connection))
                            using (SqlDataReader reader = command.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    string name = NormalizeEmployeeName(
                                        reader["FullName"].ToString());

                                    int id = Convert.ToInt32(reader["EmployeeID"]);

                                    if (employees.ContainsKey(name))
                                    {
                                        errors.Add(
                                            "В базе найдены сотрудники с одинаковым ФИО: "
                                            + name);
                                    }
                                    else
                                    {
                                        employees.Add(name, id);
                                    }
                                }
                            }

                            if (errors.Count > 0)
                            {
                                MessageBox.Show(
                                    string.Join(Environment.NewLine, errors),
                                    "Ошибки сотрудников",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);

                                return;
                            }

                            // Читаем строки сотрудников
                            foreach (var row in worksheet.RowsUsed()
                                .Where(r => r.RowNumber() > headerRow))
                            {
                                string employeeName = NormalizeEmployeeName(
                                    worksheet.Cell(
                                        row.RowNumber(),
                                        employeeColumn).GetString());

                                if (string.IsNullOrWhiteSpace(employeeName))
                                    continue;

                                if (!employees.ContainsKey(employeeName))
                                {
                                    errors.Add(
                                        "Строка " + row.RowNumber() +
                                        ": сотрудник не найден: " + employeeName);

                                    continue;
                                }

                                int employeeId = employees[employeeName];

                                foreach (var dayItem in dayColumns)
                                {
                                    int day = dayItem.Key;
                                    int column = dayItem.Value;

                                    string value = worksheet.Cell(
                                        row.RowNumber(), column)
                                        .GetFormattedString()
                                        .Trim();

                                    if (string.IsNullOrWhiteSpace(value))
                                        continue;

                                    decimal hours;
                                    decimal overtime;

                                    if (!TryParseHours(value, out hours, out overtime))
                                    {
                                        errors.Add(
                                            "Строка " + row.RowNumber() +
                                            ", день " + day +
                                            ": неверный формат часов: " + value);

                                        continue;
                                    }

                                    if (hours < 0 || hours > 24)
                                    {
                                        errors.Add(
                                            "Строка " + row.RowNumber() +
                                            ", день " + day +
                                            ": обычные часы должны быть от 0 до 24.");

                                        continue;
                                    }

                                    if (overtime < 0 || overtime > 4)
                                    {
                                        errors.Add(
                                            "Строка " + row.RowNumber() +
                                            ", день " + day +
                                            ": сверхурочные должны быть от 0 до 4.");

                                        continue;
                                    }

                                    if (hours + overtime > 24)
                                    {
                                        errors.Add(
                                            "Строка " + row.RowNumber() +
                                            ", день " + day +
                                            ": общее количество часов превышает 24.");

                                        continue;
                                    }

                                    if (overtime > 0 && hours + overtime < 8)
                                    {
                                        errors.Add(
                                            "Строка " + row.RowNumber() +
                                            ", день " + day +
                                            ": при сверхурочных общее время должно быть не менее 8 часов.");

                                        continue;
                                    }

                                    importRows.Add(new TimesheetImportRow
                                    {
                                        EmployeeID = employeeId,
                                        WorkDate = new DateTime(
                                            monthStart.Year,
                                            monthStart.Month,
                                            day),
                                        HoursWorked = hours,
                                        OvertimeHours = overtime,
                                        ExcelRow = row.RowNumber()
                                    });
                                }
                            }

                            // Проверяем ошибки до изменения базы
                            if (errors.Count > 0)
                            {
                                MessageBox.Show(
                                    string.Join(Environment.NewLine, errors),
                                    "Ошибки импорта",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);

                                return;
                            }

                            // Проверяем дубли сотрудников и дат в файле
                            var duplicates = importRows
                                .GroupBy(x => new { x.EmployeeID, x.WorkDate })
                                .Where(g => g.Count() > 1);

                            if (duplicates.Any())
                            {
                                MessageBox.Show(
                                    "В Excel обнаружены повторяющиеся записи одного сотрудника за один день.",
                                    "Ошибка импорта",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);

                                return;
                            }

                            int added = 0;
                            int updated = 0;
                            int skipped = 0;

                            using (SqlTransaction transaction =
                                connection.BeginTransaction())
                            {
                                try
                                {
                                    foreach (TimesheetImportRow item in importRows)
                                    {
                                        int timesheetId = 0;
                                        bool confirmed = false;

                                        using (SqlCommand checkCommand =
                                            new SqlCommand(@"
                                        SELECT TimesheetID, IsConfirmed
                                        FROM Timesheets
                                        WHERE EmployeeID = @EmployeeID
                                          AND WorkDate = @WorkDate",
                                                connection, transaction))
                                        {
                                            checkCommand.Parameters.Add(
                                                "@EmployeeID", SqlDbType.Int)
                                                .Value = item.EmployeeID;

                                            checkCommand.Parameters.Add(
                                                "@WorkDate", SqlDbType.Date)
                                                .Value = item.WorkDate;

                                            using (SqlDataReader reader =
                                                checkCommand.ExecuteReader())
                                            {
                                                if (reader.Read())
                                                {
                                                    timesheetId = Convert.ToInt32(
                                                        reader["TimesheetID"]);

                                                    confirmed = Convert.ToBoolean(
                                                        reader["IsConfirmed"]);
                                                }
                                            }
                                        }

                                        if (confirmed)
                                        {
                                            skipped++;
                                            continue;
                                        }

                                        if (timesheetId > 0)
                                        {
                                            using (SqlCommand updateCommand =
                                                new SqlCommand(@"
                                            UPDATE Timesheets
                                            SET HoursWorked = @HoursWorked,
                                                OvertimeHours = @OvertimeHours
                                            WHERE TimesheetID = @TimesheetID
                                              AND IsConfirmed = 0",
                                                    connection, transaction))
                                            {
                                                updateCommand.Parameters.Add(
                                                    "@HoursWorked",
                                                    SqlDbType.Decimal).Value =
                                                    item.HoursWorked;

                                                updateCommand.Parameters[
                                                    "@HoursWorked"].Precision = 5;
                                                updateCommand.Parameters[
                                                    "@HoursWorked"].Scale = 2;

                                                updateCommand.Parameters.Add(
                                                    "@OvertimeHours",
                                                    SqlDbType.Decimal).Value =
                                                    item.OvertimeHours;

                                                updateCommand.Parameters[
                                                    "@OvertimeHours"].Precision = 5;
                                                updateCommand.Parameters[
                                                    "@OvertimeHours"].Scale = 2;

                                                updateCommand.Parameters.Add(
                                                    "@TimesheetID",
                                                    SqlDbType.Int).Value =
                                                    timesheetId;

                                                if (updateCommand.ExecuteNonQuery() > 0)
                                                    updated++;
                                                else
                                                    skipped++;
                                            }
                                        }
                                        else
                                        {
                                            using (SqlCommand insertCommand =
                                                new SqlCommand(@"
                                            INSERT INTO Timesheets
                                            (
                                                EmployeeID,
                                                WorkDate,
                                                HoursWorked,
                                                OvertimeHours,
                                                IsConfirmed
                                            )
                                            VALUES
                                            (
                                                @EmployeeID,
                                                @WorkDate,
                                                @HoursWorked,
                                                @OvertimeHours,
                                                0
                                            )",
                                                    connection, transaction))
                                            {
                                                insertCommand.Parameters.Add(
                                                    "@EmployeeID",
                                                    SqlDbType.Int).Value =
                                                    item.EmployeeID;

                                                insertCommand.Parameters.Add(
                                                    "@WorkDate",
                                                    SqlDbType.Date).Value =
                                                    item.WorkDate;

                                                insertCommand.Parameters.Add(
                                                    "@HoursWorked",
                                                    SqlDbType.Decimal).Value =
                                                    item.HoursWorked;

                                                insertCommand.Parameters[
                                                    "@HoursWorked"].Precision = 5;
                                                insertCommand.Parameters[
                                                    "@HoursWorked"].Scale = 2;

                                                insertCommand.Parameters.Add(
                                                    "@OvertimeHours",
                                                    SqlDbType.Decimal).Value =
                                                    item.OvertimeHours;

                                                insertCommand.Parameters[
                                                    "@OvertimeHours"].Precision = 5;
                                                insertCommand.Parameters[
                                                    "@OvertimeHours"].Scale = 2;

                                                insertCommand.ExecuteNonQuery();
                                                added++;
                                            }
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

                            LoadMonthlyTimesheet();

                            MessageBox.Show(
                                "Импорт завершён успешно!" +
                                Environment.NewLine + Environment.NewLine +
                                "Добавлено: " + added +
                                Environment.NewLine +
                                "Обновлено: " + updated +
                                Environment.NewLine +
                                "Пропущено (подтверждённые): " + skipped,
                                "Импорт табеля",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Ошибка импорта Excel:" +
                        Environment.NewLine + ex.Message,
                        "Ошибка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }


        private DateTime ParseImportMonth(string value)
        {
            value = value.Replace("Период:", "").Trim();

            string[] parts = value.Split(
                new[] { ' ' },
                StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length < 2)
                return DateTime.MinValue;

            int year;

            if (!int.TryParse(parts[1], out year))
                return DateTime.MinValue;

            string monthName = parts[0].ToLowerInvariant();

            string[] months =
            {
        "январь", "февраль", "март", "апрель",
        "май", "июнь", "июль", "август",
        "сентябрь", "октябрь", "ноябрь", "декабрь"
    };

            for (int i = 0; i < months.Length; i++)
            {
                if (monthName.StartsWith(months[i]))
                    return new DateTime(year, i + 1, 1);
            }

            return DateTime.MinValue;
        }

        private string NormalizeEmployeeName(string name)
        {
            return string.Join(
                " ",
                name.Split(
                    new[] { ' ', '\t', '\r', '\n' },
                    StringSplitOptions.RemoveEmptyEntries))
                .Trim();
        }

        private bool TryParseHours(
            string value,
            out decimal hours,
            out decimal overtime)
        {
            hours = 0;
            overtime = 0;

            string[] parts = value.Split('/');

            if (parts.Length != 2)
                return false;

            return decimal.TryParse(
                    parts[0].Trim(),
                    NumberStyles.Number,
                    CultureInfo.CurrentCulture,
                    out hours)
                &&
                decimal.TryParse(
                    parts[1].Trim(),
                    NumberStyles.Number,
                    CultureInfo.CurrentCulture,
                    out overtime);
        }


        private bool TryReadImportDate(IXLCell cell,out DateTime date)
        {
            date = DateTime.MinValue;

            if (cell.DataType == XLDataType.DateTime)
            {
                date = cell.GetDateTime().Date;
                return true;
            }

            if (cell.DataType == XLDataType.Number)
            {
                try
                {
                    date = DateTime.FromOADate(cell.GetDouble()).Date;
                    return true;
                }
                catch
                {
                    return false;
                }
            }

            string value = cell.GetFormattedString().Trim();

            string[] formats =
            {
        "dd.MM.yyyy",
        "d.M.yyyy",
        "yyyy-MM-dd",
        "dd/MM/yyyy"
    };

            return DateTime.TryParseExact(
                value,
                formats,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out date);
        }

        private bool TryReadImportDecimal(
            IXLCell cell,
            out decimal value)
        {
            value = 0;

            if (cell.DataType == XLDataType.Number)
            {
                try
                {
                    value = Convert.ToDecimal(cell.GetDouble());
                    return true;
                }
                catch
                {
                    return false;
                }
            }

            string text = cell.GetFormattedString().Trim();

            if (decimal.TryParse(
                text,
                NumberStyles.Any,
                CultureInfo.CurrentCulture,
                out value))
            {
                return true;
            }

            text = text.Replace(',', '.');

            return decimal.TryParse(
                text,
                NumberStyles.Any,
                CultureInfo.InvariantCulture,
                out value);
        }
        private void btnTimesheetPdf_Click(object sender, EventArgs e)
        {
            ExportTimesheet("PDF");
        }

        private void btnTimesheetExcel_Click(object sender, EventArgs e)
        {
            ExportTimesheet("XLSX");
        }

        private void btnTimesheetWord_Click(object sender, EventArgs e)
        {
            ExportTimesheet("DOCX");
        }
        private void LoadCalendarTooltips(
            DateTime monthStart,
            int daysInMonth)
        {
            using (SqlConnection con = DB.GetConnection())
            {
                string query = @"
                    SELECT CalendarDate, IsWorkingDay, CalendarComment
                    FROM ProductionCalendar
                    WHERE CalendarDate >= @start
                      AND CalendarDate < @end";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@start", monthStart);
                cmd.Parameters.AddWithValue(
                    "@end", monthStart.AddMonths(1));

                con.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        DateTime date =
                            Convert.ToDateTime(reader["CalendarDate"]);

                        bool isWorking =
                            Convert.ToBoolean(reader["IsWorkingDay"]);

                        string comment =
                            reader["CalendarComment"] == DBNull.Value
                                ? ""
                                : reader["CalendarComment"].ToString();

                        string columnName = "Day_" + date.Day;

                        if (!dgvTimesheets.Columns.Contains(columnName))
                            continue;

                        DataGridViewColumn column =
                            dgvTimesheets.Columns[columnName];

                        if (!isWorking)
                        {
                            column.DefaultCellStyle.BackColor =
                                System.Drawing.Color.LightGray;
                        }

                        if (!string.IsNullOrWhiteSpace(comment))
                            column.ToolTipText = comment;
                    }
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            EditSelectedCell();
        }

        private void EditSelectedCell()
        {
            if (dgvTimesheets.CurrentCell == null)
                return;

            string columnName =
                dgvTimesheets.CurrentCell.OwningColumn.Name;

            if (!columnName.StartsWith("Day_"))
            {
                MessageBox.Show(
                    "Выберите ячейку с датой.",
                    "Редактирование");

                return;
            }

            int employeeID = Convert.ToInt32(
                dgvTimesheets.CurrentRow.Cells["EmployeeID"].Value);

            DateTime workDate =
                (DateTime)dgvTimesheets.CurrentCell.OwningColumn.Tag;

            int timesheetID = GetTimesheetID(
                employeeID, workDate);

            if (timesheetID == 0)
            {
                MessageBox.Show("Запись табеля не найдена.");
                return;
            }

            if (IsTimesheetConfirmed(timesheetID))
            {
                MessageBox.Show(
                    "Эта запись уже подтверждена. Редактирование запрещено.",
                    "Табель подтверждён",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            using (TimesheetEditForm f =
                new TimesheetEditForm(timesheetID))
            {
                if (f.ShowDialog() == DialogResult.OK)
                {
                    if (SaveTimesheet(f, timesheetID))
                        LoadMonthlyTimesheet();
                }
            }
        }

        private int GetTimesheetID(int employeeID, DateTime date)
        {
            using (SqlConnection con = DB.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    @"SELECT TimesheetID
                      FROM Timesheets
                      WHERE EmployeeID = @employee
                        AND WorkDate = @date",
                    con);

                cmd.Parameters.AddWithValue("@employee", employeeID);
                cmd.Parameters.AddWithValue("@date", date.Date);

                con.Open();

                object result = cmd.ExecuteScalar();

                if (result == null || result == DBNull.Value)
                    return 0;

                return Convert.ToInt32(result);
            }
        }

        private bool IsTimesheetConfirmed(int timesheetID)
        {
            using (SqlConnection con = DB.GetConnection())
            {
                string query = @"
            SELECT IsConfirmed
            FROM Timesheets
            WHERE TimesheetID = @id";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@id", timesheetID);

                    con.Open();

                    object result = cmd.ExecuteScalar();

                    return result != null &&
                           result != DBNull.Value &&
                           Convert.ToBoolean(result);
                }
            }
        }

        private bool SaveTimesheet(TimesheetEditForm f, int id)
        {
            if (f.HoursWorked < 0 ||
                f.OvertimeHours < 0 ||
                f.HoursWorked > 24 ||
                f.OvertimeHours > 4 ||
                f.HoursWorked + f.OvertimeHours > 24)
            {
                MessageBox.Show(
                    "Некорректное количество рабочих часов.");

                return false;
            }

            if (f.OvertimeHours > 0 &&
                f.HoursWorked + f.OvertimeHours < 8)
            {
                MessageBox.Show(
                    "Нельзя указать сверхурочные, если общее " +
                    "рабочее время за день меньше 8 часов.");

                return false;
            }

            using (SqlConnection con = DB.GetConnection())
            {
                string query = @"
                    UPDATE Timesheets SET
                        EmployeeID = @employee,
                        WorkDate = @date,
                        HoursWorked = @hours,
                        OvertimeHours = @overtime,
                        Comment = @comment,
                        IsConfirmed = 0
                    WHERE TimesheetID = @id
                    AND IsConfirmed = 0";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@employee", f.EmployeeID);
                cmd.Parameters.AddWithValue("@date", f.WorkDate.Date);
                cmd.Parameters.AddWithValue("@hours", f.HoursWorked);
                cmd.Parameters.AddWithValue("@overtime", f.OvertimeHours);

                cmd.Parameters.AddWithValue(
                    "@comment",
                    string.IsNullOrWhiteSpace(f.Comment)
                        ? (object)DBNull.Value
                        : f.Comment);

                cmd.Parameters.AddWithValue("@id", id);

                try
                {
                    con.Open();

                    int affected = cmd.ExecuteNonQuery();

                    if (affected == 0)
                    {
                        MessageBox.Show(
                            "Запись уже подтверждена или не найдена. Изменение невозможно.");

                        return false;
                    }
                }
                catch (SqlException ex)
                {
                    MessageBox.Show(
                        "Не удалось сохранить запись:\n" + ex.Message);

                    return false;
                }
            }

            return true;
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            if (cmbMonth.SelectedIndex < 0)
            {
                MessageBox.Show("Выберите месяц.");
                return;
            }

            DateTime monthStart = GetSelectedMonth();
            DateTime monthEnd = monthStart.AddMonths(1);

            DialogResult result = MessageBox.Show(
                "Подтвердить табель за " +
                cmbMonth.SelectedItem + " " +
                numYear.Value + " года?\n\n" +
                "После подтверждения редактирование записей будет запрещено.",
                "Подтверждение табеля",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection con = DB.GetConnection())
                {
                    con.Open();

                    string query = @"
                UPDATE Timesheets
                SET IsConfirmed = 1
                WHERE WorkDate >= @start
                  AND WorkDate < @end
                  AND IsConfirmed = 0";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@start", monthStart);
                    cmd.Parameters.AddWithValue("@end", monthEnd);

                    int affected = cmd.ExecuteNonQuery();

                    MessageBox.Show(
                        "Табель подтверждён.\n" +
                        "Подтверждено записей: " + affected,
                        "Подтверждение",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }

                LoadMonthlyTimesheet();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка подтверждения табеля:\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
