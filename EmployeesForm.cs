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

namespace PayrollSystem.Forms
{
    public partial class EmployeesForm : Form
    {

        private bool isChiefAccountant;
        public EmployeesForm(string role)
        {
            InitializeComponent();

            isChiefAccountant = role == "Главный бухгалтер";


            btnAdd.Click += btnAdd_Click;
            btnEdit.Click += btnEdit_Click;
            btnDelete.Click += btnDelete_Click;
            btnRefresh.Click += (s, e) => LoadEmployees();
            btnClose.Click += (s, e) => Close();

            dgvEmployees.ReadOnly = true;
            dgvEmployees.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvEmployees.MultiSelect = false;
            dgvEmployees.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            LoadEmployees();
        }

        private void LoadEmployees()
        {
            using (SqlConnection con = DB.GetConnection())
            {
                string query = @"
            SELECT
                e.EmployeeID,
                e.LastName AS [Фамилия],
                e.FirstName AS [Имя],
                e.MiddleName AS [Отчество],
                p.PositionName AS [Должность],
                pt.PaymentTypeName AS [Форма оплаты],
                ws.ScheduleName AS [Рабочий график],
                e.HourlyRate AS [Ставка за час],
                e.PieceRate AS [Расценка],
                e.HireDate AS [Дата приёма]
            FROM Employees e
            INNER JOIN Positions p
                ON e.PositionID = p.PositionID
            INNER JOIN PaymentTypes pt
                ON e.PaymentTypeID = pt.PaymentTypeID
            INNER JOIN WorkSchedules ws
                ON e.ScheduleID = ws.ScheduleID
            ORDER BY e.LastName, e.FirstName";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvEmployees.DataSource = dt;

                if (dgvEmployees.Columns["EmployeeID"] != null)
                    dgvEmployees.Columns["EmployeeID"].Visible = false;
            }
        }

        private int GetSelectedEmployeeID()
        {
            if (dgvEmployees.CurrentRow == null)
                return 0;

            return Convert.ToInt32(
                dgvEmployees.CurrentRow.Cells["EmployeeID"].Value);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (EmployeeEditForm f = new EmployeeEditForm(0, isChiefAccountant))
            {
                if (f.ShowDialog() == DialogResult.OK)
                {
                    SaveEmployee(f, 0);
                    LoadEmployees();
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            int id = GetSelectedEmployeeID();

            if (id == 0)
            {
                MessageBox.Show("Выберите сотрудника.");
                return;
            }

            using (EmployeeEditForm f = new EmployeeEditForm(id, isChiefAccountant))
            {
                if (f.ShowDialog() == DialogResult.OK)
                {
                    SaveEmployee(f, id);
                    LoadEmployees();
                }
            }
        }

        private void SaveEmployee(EmployeeEditForm f, int id)
        {
            using (SqlConnection con = DB.GetConnection())
            {
                string query;

                if (id == 0)
                {
                    query = @"
                        INSERT INTO Employees
                        (LastName, FirstName, MiddleName,
                         PositionID, PaymentTypeID, ScheduleID,
                         HourlyRate, PieceRate, HireDate)
                        VALUES
                        (@last, @first, @middle,
                         @position, @payment, @schedule,
                         @hourly, @piece, GETDATE())";
                }
                else
                {
                    query = @"
                        UPDATE Employees SET
                            LastName = @last,
                            FirstName = @first,
                            MiddleName = @middle,
                            PositionID = @position,
                            PaymentTypeID = @payment,
                            ScheduleID = @schedule,
                            HourlyRate = CASE WHEN @isChief = 1 THEN @hourly ELSE HourlyRate END,
                            PieceRate = CASE WHEN @isChief = 1 THEN @piece ELSE PieceRate END
                        WHERE EmployeeID = @id";
                }

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@last", f.LastName);
                cmd.Parameters.AddWithValue("@first", f.FirstName);
                cmd.Parameters.AddWithValue("@middle",
                    string.IsNullOrWhiteSpace(f.MiddleName)
                        ? (object)DBNull.Value : f.MiddleName);

                cmd.Parameters.AddWithValue("@position", f.PositionID);
                cmd.Parameters.AddWithValue("@payment", f.PaymentTypeID);
                cmd.Parameters.AddWithValue("@schedule", f.ScheduleID);
                cmd.Parameters.AddWithValue("@hourly", f.HourlyRate);
                cmd.Parameters.AddWithValue("@piece", f.PieceRate);
                cmd.Parameters.AddWithValue("@isChief", isChiefAccountant ? 1 : 0);

                if (id != 0)
                    cmd.Parameters.AddWithValue("@id", id);

                con.Open();
                //
                cmd.ExecuteNonQuery();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int id = GetSelectedEmployeeID();

            if (id == 0)
            {
                MessageBox.Show("Выберите сотрудника.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Удалить выбранного сотрудника?",
                "Подтверждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            using (SqlConnection con = DB.GetConnection())
            {
                con.Open();

                string checkQuery = @"
            SELECT
                CASE WHEN
                    EXISTS (SELECT 1 FROM Timesheets WHERE EmployeeID = @id)
                    OR EXISTS (SELECT 1 FROM WorkRecords WHERE EmployeeID = @id)
                    OR EXISTS (SELECT 1 FROM Payroll WHERE EmployeeID = @id)
                    OR EXISTS (SELECT 1 FROM EmployeePlans WHERE EmployeeID = @id)
                    OR EXISTS (SELECT 1 FROM Advances WHERE EmployeeID = @id)
                THEN 1 ELSE 0 END";

                using (SqlCommand checkCmd = new SqlCommand(checkQuery, con))
                {
                    checkCmd.Parameters.AddWithValue("@id", id);

                    int hasRecords = Convert.ToInt32(checkCmd.ExecuteScalar());

                    if (hasRecords == 1)
                    {
                        MessageBox.Show(
                            "Нельзя удалить сотрудника, так как с ним связаны табели, " +
                            "начисления, планы, авансы или записи о выполненных работах.",
                            "Удаление невозможно",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

                        return;
                    }
                }

                string deleteQuery =
                    "DELETE FROM Employees WHERE EmployeeID = @id";

                using (SqlCommand cmd = new SqlCommand(deleteQuery, con))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }

            LoadEmployees();

            MessageBox.Show("Сотрудник удалён.");
        }
    }
}
