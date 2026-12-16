using System;
using System.Data.SqlClient;
using PayrollSystem.Data;

namespace PayrollSystem.Services
{
    public class PayrollCalculator
    {
        public void Calculate(
            int employeeID,
            DateTime periodStart,
            DateTime periodEnd,
            int userID)
        {
            using (SqlConnection con = DB.GetConnection())
            {
                con.Open();

                // Получаем тип оплаты, ставку и оклад сотрудника
                string employeeQuery = @"
                    SELECT
                        e.PaymentTypeID,
                        e.HourlyRate,
                        p.MonthlySalary
                    FROM Employees e
                    INNER JOIN Positions p
                        ON e.PositionID = p.PositionID
                    WHERE e.EmployeeID = @id";

                SqlCommand employeeCmd =
                    new SqlCommand(employeeQuery, con);

                employeeCmd.Parameters.AddWithValue(
                    "@id", employeeID);

                int paymentType;
                decimal hourlyRate;
                decimal positionSalary;

                using (SqlDataReader r =
                    employeeCmd.ExecuteReader())
                {
                    if (!r.Read())
                        throw new Exception("Сотрудник не найден.");

                    paymentType =
                        Convert.ToInt32(r["PaymentTypeID"]);

                    hourlyRate =
                        Convert.ToDecimal(r["HourlyRate"]);

                    positionSalary =
                        Convert.ToDecimal(r["MonthlySalary"]);
                }

                decimal hours = 0;
                decimal overtime = 0;
                decimal workAmount = 0;

                // Получаем часы и сверхурочные
                SqlCommand timeCmd = new SqlCommand(@"
                    SELECT
                        ISNULL(SUM(HoursWorked), 0),
                        ISNULL(SUM(OvertimeHours), 0)
                    FROM Timesheets
                    WHERE EmployeeID = @id
                      AND WorkDate >= @start
                      AND WorkDate < @endNext", con);

                timeCmd.Parameters.AddWithValue(
                    "@id", employeeID);

                timeCmd.Parameters.AddWithValue(
                    "@start", periodStart.Date);

                timeCmd.Parameters.AddWithValue(
                    "@endNext", periodEnd.Date.AddDays(1));

                using (SqlDataReader r =
                    timeCmd.ExecuteReader())
                {
                    if (r.Read())
                    {
                        hours = Convert.ToDecimal(r[0]);
                        overtime = Convert.ToDecimal(r[1]);
                    }
                }

                // Получаем сумму выполненных работ
                SqlCommand workCmd = new SqlCommand(@"
                    SELECT ISNULL(SUM(Quantity * UnitPrice), 0)
                    FROM WorkRecords
                    WHERE EmployeeID = @id
                      AND WorkDate >= @start
                      AND WorkDate < @endNext", con);

                workCmd.Parameters.AddWithValue(
                    "@id", employeeID);

                workCmd.Parameters.AddWithValue(
                    "@start", periodStart.Date);

                workCmd.Parameters.AddWithValue(
                    "@endNext", periodEnd.Date.AddDays(1));

                workAmount =
                    Convert.ToDecimal(workCmd.ExecuteScalar());

                // Расчёт повременной и сдельной частей
                decimal timeSalary = 0;
                decimal pieceSalary = 0;

                if (paymentType == 1)
                {
                    timeSalary = hourlyRate *
                        (hours + overtime * 1.5M);
                }
                else if (paymentType == 2)
                {
                    pieceSalary = workAmount;
                }
                else if (paymentType == 3)
                {
                    timeSalary = hourlyRate *
                        (hours + overtime * 1.5M);

                    pieceSalary = workAmount;
                }

                // Оклад + повременная + сдельная часть
                decimal total =
                    positionSalary + timeSalary + pieceSalary;

                // Сохраняем расчёт зарплаты
                SqlCommand insertCmd = new SqlCommand(@"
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
                        Status
                    )
                    VALUES
                    (
                        @employee,
                        @start,
                        @end,
                        @hours,
                        @overtime,
                        @work,
                        @positionSalary,
                        @time,
                        @piece,
                        0,
                        @total,
                        @user,
                        GETDATE(),
                        N'На проверке'
                    )", con);

                insertCmd.Parameters.AddWithValue(
                    "@employee", employeeID);

                insertCmd.Parameters.AddWithValue(
                    "@start", periodStart.Date);

                insertCmd.Parameters.AddWithValue(
                    "@end", periodEnd.Date);

                insertCmd.Parameters.AddWithValue(
                    "@hours", hours);

                insertCmd.Parameters.AddWithValue(
                    "@overtime", overtime);

                insertCmd.Parameters.AddWithValue(
                    "@work", workAmount);

                insertCmd.Parameters.AddWithValue(
                    "@positionSalary", positionSalary);

                insertCmd.Parameters.AddWithValue(
                    "@time", timeSalary);

                insertCmd.Parameters.AddWithValue(
                    "@piece", pieceSalary);

                insertCmd.Parameters.AddWithValue(
                    "@total", total);

                insertCmd.Parameters.AddWithValue(
                    "@user", userID);

                insertCmd.ExecuteNonQuery();
            }
        }
    }
}