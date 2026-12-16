
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using PayrollSystem.Data;

namespace PayrollSystem.Forms
{
    public partial class EmployeeEditForm : Form
    {


        public string LastName { get; private set; }
        public string FirstName { get; private set; }
        public string MiddleName { get; private set; }

        public int PositionID { get; private set; }
        public int ScheduleID { get; private set; }
        public int PaymentTypeID { get; private set; }

        public decimal HourlyRate { get; private set; }
        public decimal PieceRate { get; private set; }

        private bool isChiefAccountant;



        public EmployeeEditForm(int employeeID = 0, bool isChief = false)
        {
            InitializeComponent();

            StartPosition = FormStartPosition.CenterParent;
            isChiefAccountant = isChief;

            btnSave.Click += btnSave_Click;
            btnCancel.Click += (s, e) =>
            {
                DialogResult = DialogResult.Cancel;
                Close();
            };

            LoadReferences();
            LoadSchedules();


            if (employeeID > 0)
            {
                LoadEmployee(employeeID);
            }
            else
            {
                txtHourly.Text = "0";
                txtPiece.Text = "0";
            
            }

            

            // Подключаем событие после загрузки сотрудника,
            // чтобы не перезаписать его сохранённые ставки.
            cmbPosition.SelectedIndexChanged +=
                cmbPosition_SelectedIndexChanged;

            // Для нового сотрудника применяем нормативы должности.
            if (employeeID == 0)
            {
                ApplyPositionDefaults();
            }

            // Обычный бухгалтер не может изменять ставки вручную.
            txtHourly.ReadOnly = !isChiefAccountant;
            txtPiece.ReadOnly = !isChiefAccountant;

        }

        private void LoadReferences()
        {
            using (SqlConnection con = DB.GetConnection())
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT PositionID, PositionName, DefaultHourlyRate, DefaultPieceRate FROM Positions ORDER BY PositionName",
                    con);

                DataTable positions = new DataTable();
                da.Fill(positions);

                cmbPosition.DataSource = positions;
                cmbPosition.DisplayMember = "PositionName";
                cmbPosition.ValueMember = "PositionID";

                da = new SqlDataAdapter(
                    "SELECT PaymentTypeID, PaymentTypeName FROM PaymentTypes ORDER BY PaymentTypeID",
                    con);

                DataTable payments = new DataTable();
                da.Fill(payments);

                cmbPayment.DataSource = payments;
                cmbPayment.DisplayMember = "PaymentTypeName";
                cmbPayment.ValueMember = "PaymentTypeID";
            }
        }


        private void cmbPosition_SelectedIndexChanged(
    object sender, EventArgs e)
        {
            ApplyPositionDefaults();
        }

        private void ApplyPositionDefaults()
        {
            DataRowView selectedPosition =
                cmbPosition.SelectedItem as DataRowView;

            if (selectedPosition == null)
                return;

            decimal hourlyRate = Convert.ToDecimal(
                selectedPosition["DefaultHourlyRate"]);

            decimal pieceRate = Convert.ToDecimal(
                selectedPosition["DefaultPieceRate"]);

            txtHourly.Text = hourlyRate.ToString("0.00");
            txtPiece.Text = pieceRate.ToString("0.00");
        }

        private void LoadSchedules()
        {
            using (SqlConnection con = DB.GetConnection())
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    @"SELECT ScheduleID, ScheduleName
              FROM WorkSchedules
              WHERE IsActive = 1
              ORDER BY ScheduleName",
                    con);

                DataTable schedules = new DataTable();
                da.Fill(schedules);

                cmbSchedule.DataSource = schedules;
                cmbSchedule.DisplayMember = "ScheduleName";
                cmbSchedule.ValueMember = "ScheduleID";
            }
        }

        private void LoadEmployee(int id)
        {
            using (SqlConnection con = DB.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT * FROM Employees WHERE EmployeeID = @id",
                    con);

                cmd.Parameters.AddWithValue("@id", id);

                con.Open();

                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    if (r.Read())
                    {

                        txtLast.Text = r["LastName"].ToString();
                        txtFirst.Text = r["FirstName"].ToString();
                        txtMiddle.Text =
                            r["MiddleName"] == DBNull.Value
                                ? ""
                                : r["MiddleName"].ToString();

                        txtHourly.Text = Convert.ToDecimal(
                            r["HourlyRate"]).ToString();

                        txtPiece.Text = Convert.ToDecimal(
                            r["PieceRate"]).ToString();

                        cmbSchedule.SelectedValue = Convert.ToInt32(r["ScheduleID"]);

                        cmbPosition.SelectedValue =
                            Convert.ToInt32(r["PositionID"]);

                        cmbPayment.SelectedValue =
                            Convert.ToInt32(r["PaymentTypeID"]);
                    }
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            decimal hourly;
            decimal piece;

            if (string.IsNullOrWhiteSpace(txtLast.Text) ||
                string.IsNullOrWhiteSpace(txtFirst.Text))
            {
                MessageBox.Show("Заполните фамилию и имя.");
                return;
            }

            if (!decimal.TryParse(txtHourly.Text, out hourly) ||
                !decimal.TryParse(txtPiece.Text, out piece) ||
                hourly < 0 || piece < 0)
            {
                MessageBox.Show("Введите корректные ставки.");
                return;
            }

            if (cmbPosition.SelectedValue == null ||
                cmbPayment.SelectedValue == null)
            {
                MessageBox.Show("Выберите должность и форму оплаты.");
                return;
            }

            if (cmbPosition.SelectedValue == null ||
                cmbPayment.SelectedValue == null ||
                cmbSchedule.SelectedValue == null)
            {
                MessageBox.Show("Выберите должность, форму оплаты и рабочий график.");
                return;
            }

            LastName = txtLast.Text.Trim();
            FirstName = txtFirst.Text.Trim();
            MiddleName = txtMiddle.Text.Trim();

            PositionID = Convert.ToInt32(cmbPosition.SelectedValue);
            ScheduleID = Convert.ToInt32(cmbSchedule.SelectedValue);
            PaymentTypeID = Convert.ToInt32(cmbPayment.SelectedValue);


            HourlyRate = hourly;
            PieceRate = piece;

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
