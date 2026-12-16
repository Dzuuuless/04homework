
using System;
using System.Windows.Forms;

namespace PayrollSystem.Forms
{
    public partial class MainForm : Form
    {
        private int userID;
        private string userLogin;
        private string userRole;

        public MainForm(int userID, string login, string role)
        {
            InitializeComponent();

            this.userID = userID;
            this.userLogin = login;
            this.userRole = role;

            btnEmployees.Click += (s, e) =>
            {
                using (EmployeesForm f = new EmployeesForm(userRole))
                    f.ShowDialog();
            };

            btnTimesheet.Click += (s, e) =>
            {
                using (TimesheetForm f = new TimesheetForm())
                    f.ShowDialog();
            };

            btnWorkRecords.Click += (s, e) =>
            {
                using (WorkRecordsForm f = new WorkRecordsForm())
                    f.ShowDialog();
            };

            btnPayroll.Click += (s, e) =>
            {
                using (PayrollForm f = new PayrollForm(userID, userRole))
                    f.ShowDialog();
            };

            btnApproval.Click += (s, e) =>
            {
                using (ApprovalForm f = new ApprovalForm(userID, userRole))
                    f.ShowDialog();
            };

            // Утверждать зарплату может только главный бухгалтер
            btnApproval.Visible = userRole == "Главный бухгалтер";
            
            btnExit.Click += (s, e) => Close();
        }

        private void btnEmployeePlan_Click(object sender, EventArgs e)
        {
            using (EmployeePlanForm f =
                new EmployeePlanForm(userRole == "Главный бухгалтер"))
            {
                f.ShowDialog();
            }
        }

        private void btnAdvance_Click(object sender, EventArgs e)
        {
            using (AdvanceForm f = new AdvanceForm())
                f.ShowDialog();
        }

        private void btnWorkTypes_Click(object sender, EventArgs e)
        {
            using (WorkTypesForm f = new WorkTypesForm())
                f.ShowDialog();
        }
    }
}
