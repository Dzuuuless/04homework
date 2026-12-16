
using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using PayrollSystem.Data;

namespace PayrollSystem.Forms
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();

            txtPassword.UseSystemPasswordChar = true;

            btnLogin.Click += btnLogin_Click;
            btnExit.Click += btnExit_Click;

            AcceptButton = btnLogin;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLogin.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Введите логин и пароль.");
                return;
            }

            using (SqlConnection con = DB.GetConnection())
            {
                string query = @"
                    SELECT UserID, Login, RoleName
                    FROM Users
                    INNER JOIN Roles ON Users.RoleID = Roles.RoleID
                    WHERE Login = @login
                      AND PasswordHash = @password
                      AND IsActive = 1";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@login", txtLogin.Text.Trim());
                cmd.Parameters.AddWithValue("@password", txtPassword.Text);

                con.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int userID = Convert.ToInt32(reader["UserID"]);
                        string login = reader["Login"].ToString();
                        string role = reader["RoleName"].ToString();

                        Hide();

                        using (MainForm main = new MainForm(userID, login, role))
                        {
                            main.ShowDialog();
                        }

                        Close();
                    }
                    else
                    {
                        MessageBox.Show("Неверный логин или пароль.");
                    }
                }
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
